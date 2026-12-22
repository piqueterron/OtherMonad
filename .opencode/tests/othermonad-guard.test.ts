import { $ } from "bun"
import { afterAll, beforeAll, describe, expect, test } from "bun:test"
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from "node:fs"
import { tmpdir } from "node:os"
import { join, relative, resolve } from "node:path"
import Guard from "../plugins/othermonad-guard.ts"

type GuardHooks = Awaited<ReturnType<typeof Guard>>
type Fixture = { dir: string; hooks: GuardHooks }

const REPO = resolve(import.meta.dir, "../..")
const TOOL_OUTPUT = "tool result"
const SESSION = { sessionID: "session", callID: "call" }
const LANGUAGE = "DOTNET_CLI_UI_LANGUAGE"
const PROBE = "src/OtherMonad.Result/Result.Probe.cs"
const TEST_CLASS = "tests/OtherMonad.Result.Tests/Result.ProbeShould.cs"

let root = ""
let onMain: Fixture
let onFeature: Fixture
let repo: GuardHooks
const originalLanguage = process.env[LANGUAGE]

beforeAll(async () => {
  root = mkdtempSync(join(tmpdir(), "othermonad-guard-"))
  onMain = await fixture("main", {
    [TEST_CLASS]: testClass("Match"),
    [PROBE]: documented,
    "Directory.Build.props": "<Project>\n  <NoWarn>$(NoWarn);1591</NoWarn>\n</Project>\n",
    "OtherMonad.Result.csproj": '<Project>\n  <ItemGroup>\n    <PackageReference Include="X" />\n  </ItemGroup>\n</Project>\n',
    ".editorconfig": "root = true\n\ndotnet_diagnostic.CS1591.severity = error\n",
  })
  onFeature = await fixture("feature/probe", {})
  repo = await Guard({ directory: REPO, worktree: REPO, $ } as never)
})

afterAll(() => {
  rmSync(root, { recursive: true, force: true })
  if (originalLanguage === undefined) delete process.env[LANGUAGE]
  else process.env[LANGUAGE] = originalLanguage
})

async function fixture(branch: string, files: Record<string, string>): Promise<Fixture> {
  const dir = join(root, branch.replace("/", "-"))
  mkdirSync(dir, { recursive: true })
  await $`git init -q`.cwd(dir).quiet()
  await $`git checkout -q -b ${branch}`.cwd(dir).quiet()
  for (const [path, content] of Object.entries(files)) {
    mkdirSync(join(dir, path, ".."), { recursive: true })
    writeFileSync(join(dir, path), content)
  }
  const hooks = await Guard({ directory: dir, worktree: dir, $ } as never)
  return { dir, hooks }
}

function file(dir: string, path: string): string {
  return join(dir, path).replace(/\\/g, "/")
}

/** Applies an edit or a write to disk first, as OpenCode does before the hook runs. */
function apply(tool: "edit" | "write", args: Record<string, unknown>): void {
  const path = args.filePath as string
  if (tool === "write") {
    mkdirSync(join(path, ".."), { recursive: true })
    writeFileSync(path, args.content as string)
    return
  }
  writeFileSync(path, readFileSync(path, "utf8").replace(args.oldString as string, args.newString as string))
}

/** Message of the error that blocks a shell command, or undefined when it may run. */
async function block(hooks: GuardHooks, command: string): Promise<string | undefined> {
  try {
    await hooks["tool.execute.before"]({ tool: "bash", ...SESSION }, { args: { command } })
    return undefined
  } catch (error) {
    return (error as Error).message
  }
}

/** Text appended to a tool result after an edit or a write. */
async function notes(
  hooks: GuardHooks,
  tool: "edit" | "write",
  args: Record<string, unknown>,
  options: { apply?: boolean } = {},
): Promise<string> {
  if (options.apply !== false) apply(tool, args)
  const output = { title: "", output: TOOL_OUTPUT, metadata: {} }
  await hooks["tool.execute.after"]({ tool, ...SESSION, args }, output)
  return output.output.slice(TOOL_OUTPUT.length)
}

function csharp(lines: string[]): string {
  return lines.join("\r\n")
}

function testClass(operation: string): string {
  return csharp(["namespace Monads.Result.Tests;", "", `public class Result${operation}Should`, "{", "}", ""])
}

const documented = csharp([
  "namespace OtherMonad;",
  "",
  "/// <summary>Probe extensions.</summary>",
  "public static partial class Probe",
  "{",
  "    /// <summary>Doubles a value.</summary>",
  "    [MethodImpl(MethodImplOptions.AggressiveInlining)]",
  "    public static int Map(int value) => value;",
  "",
  "    /// <summary>Factory.</summary>",
  "    public readonly struct Create",
  "    {",
  "    }",
  "",
  "    /// <summary>Deferred value.</summary>",
  "    public delegate TResult Deferred<out TResult>();",
  "}",
  "",
])

const types = csharp([
  "namespace OtherMonad;",
  "",
  "public readonly struct Create",
  "{",
  "}",
  "",
  "public delegate TResult Deferred<out TResult>();",
  "",
  "public static partial class Probe",
  "{",
  "}",
  "",
])

function sourceFiles(directory: string): string[] {
  return readdirSync(directory, { withFileTypes: true }).flatMap((entry) => {
    const path = join(directory, entry.name)
    return entry.isDirectory() ? sourceFiles(path) : path.endsWith(".cs") ? [path] : []
  })
}

describe("shell.env", () => {
  test("sets the .NET CLI language to English when none is configured", async () => {
    delete process.env[LANGUAGE]
    const output: { env: Record<string, string> } = { env: {} }

    await onMain.hooks["shell.env"]({ cwd: onMain.dir }, output)

    expect(output.env[LANGUAGE]).toBe("en-US")
  })

  test("keeps a language that is already configured", async () => {
    process.env[LANGUAGE] = "es-ES"
    const output: { env: Record<string, string> } = { env: {} }

    await onMain.hooks["shell.env"]({ cwd: onMain.dir }, output)

    expect(output.env[LANGUAGE]).toBeUndefined()
  })
})

describe("tool.execute.before", () => {
  test("blocks publishing a package to NuGet", async () => {
    const reason = await block(
      onMain.hooks,
      "dotnet nuget push src/OtherMonad.Result/bin/Debug/OtherMonad.Result.1.0.0.nupkg --api-key key",
    )

    expect(reason).toContain("nuget push")
  })

  test("lets the documented build, test and push commands run", async () => {
    for (const command of ["dotnet build OtherMonad.slnx", "dotnet test OtherMonad.slnx -f net10.0", "git push origin main", "dotnet clean"]) {
      expect(await block(onMain.hooks, command)).toBeUndefined()
    }
  })

  test("blocks a forced or deleting push that affects main", async () => {
    const commands = [
      "git push --force origin main",
      "git push -f origin main",
      "git push origin +main",
      "git push origin --delete main",
      `cd ${file(onMain.dir, "")}; git push origin :main`,
      "dotnet test OtherMonad.slnx -f net10.0; git push --force origin main",
    ]
    for (const command of commands) {
      expect((await block(onMain.hooks, command)) ?? "").toContain("git push")
      expect((await block(onFeature.hooks, command)) ?? "").toContain("git push")
    }

    expect((await block(onMain.hooks, "git push --force")) ?? "").toContain("git push")
  })

  test("lets a force push to another branch run outside main", async () => {
    for (const command of ["git push --force origin feature/probe", "git push -f"]) {
      expect(await block(onFeature.hooks, command)).toBeUndefined()
    }
  })

  test("blocks deleting a protected repository directory", async () => {
    const src = file(onMain.dir, "src")
    for (const [command, target] of [
      ["Remove-Item -Recurse -Force src", "src"],
      ["Remove-Item -LiteralPath tests -Recurse", "tests"],
      ["rm -rf ./.git", "./.git"],
      ["rmdir /s benchmarks", "benchmarks"],
      [`Remove-Item -Recurse -Force ${src}`, src],
      ["Remove-Item -Recurse -Force .github", ".github"],
      ["rm -rf .", "."],
    ] as const) {
      expect((await block(onMain.hooks, command)) ?? "").toContain(`"${target}"`)
    }
  })

  test("lets clean-up of build output and unrelated commands run", async () => {
    for (const command of [
      "Remove-Item -Recurse -Force src\\OtherMonad.Maybe\\bin",
      "Remove-Item -Recurse -Force bin, obj",
      `Remove-Item -Recurse -Force ${onMain.dir}\\tests\\OtherMonad.Result.Tests\\obj`,
      "git rm --cached README.md",
      "dotnet format OtherMonad.slnx",
    ]) {
      expect(await block(onMain.hooks, command)).toBeUndefined()
    }
  })

  test("ignores tools other than bash", async () => {
    let threw = false
    try {
      await onMain.hooks["tool.execute.before"]({ tool: "read", ...SESSION }, { args: { filePath: ".env" } })
    } catch {
      threw = true
    }

    expect(threw).toBe(false)
  })
})

describe("tool.execute.after", () => {
  test("hints at a test class without a Trait attribute", async () => {
    const output = await notes(onMain.hooks, "write", { filePath: file(onMain.dir, TEST_CLASS), content: testClass("Match") })

    expect(output).toContain('[Trait("<Type>", "<Operation>")]')
  })

  test("accepts a test class that carries a Trait attribute", async () => {
    const withTrait = testClass("Match").replace("{\r\n}", '[Trait("Result", "Match")]\r\n{\r\n}')

    const output = await notes(onMain.hooks, "write", { filePath: file(onMain.dir, TEST_CLASS), content: withTrait })

    expect(output).toBe("")
  })

  test("hints at a pragma that an edit adds", async () => {
    const output = await notes(onMain.hooks, "edit", {
      filePath: file(onMain.dir, PROBE),
      oldString: "namespace OtherMonad;",
      newString: "namespace OtherMonad;\r\n\r\n#pragma warning disable CS0168",
    })

    expect(output).toContain("#pragma warning disable")
  })

  test("does not hint at a pragma that is already in the file", async () => {
    writeFileSync(join(onMain.dir, PROBE), `#pragma warning disable CS0168\r\n${documented}`)

    const output = await notes(onMain.hooks, "edit", {
      filePath: file(onMain.dir, PROBE),
      oldString: "public static int Map(int value) => value;",
      newString: "public static int Map(int value) => value * 2;",
    })

    expect(output).toBe("")
  })

  test("hints at warning suppressions and at package versions in project files", async () => {
    const noWarn = await notes(onMain.hooks, "edit", {
      filePath: file(onMain.dir, "Directory.Build.props"),
      oldString: "<NoWarn>$(NoWarn);1591</NoWarn>",
      newString: "<NoWarn>$(NoWarn);1591;CS8602</NoWarn>",
    })
    const severity = await notes(onMain.hooks, "edit", {
      filePath: file(onMain.dir, ".editorconfig"),
      oldString: "dotnet_diagnostic.CS1591.severity = error",
      newString: "dotnet_diagnostic.CS1591.severity = none",
    })
    const version = await notes(onMain.hooks, "edit", {
      filePath: file(onMain.dir, "OtherMonad.Result.csproj"),
      oldString: '<PackageReference Include="X" />',
      newString: '<PackageReference Include="X" Version="1.0.0" />',
    })

    expect(noWarn).toContain("warning suppression")
    expect(severity).toContain("warning suppression")
    expect(version).toContain("Directory.Packages.props")
  })

  test("hints at a public member without XML documentation, with its line number", async () => {
    writeFileSync(join(onMain.dir, PROBE), documented)
    const undocumented = documented.replace("    /// <summary>Doubles a value.</summary>\r\n", "")

    const output = await notes(onMain.hooks, "edit", {
      filePath: file(onMain.dir, PROBE),
      oldString: documented,
      newString: undocumented,
    })

    expect(output).toContain("Line 7")
    expect(output).toContain("public static int Map(int value) => value;")
  })

  test("accepts documented members and type declarations", async () => {
    const probe = file(onMain.dir, PROBE)

    expect(await notes(onMain.hooks, "write", { filePath: probe, content: documented })).toBe("")
    expect(await notes(onMain.hooks, "write", { filePath: probe, content: types })).toBe("")
  })

  test("leaves files with other names alone", async () => {
    const output = await notes(onMain.hooks, "write", {
      filePath: file(onMain.dir, "README.md"),
      content: "#pragma warning disable CS0168",
    })

    expect(output).toBe("")
  })

  test("reports nothing for the current library sources", async () => {
    for (const path of sourceFiles(join(REPO, "src"))) {
      const relativePath = relative(REPO, path).replace(/\\/g, "/")

      expect(await notes(repo, "write", { filePath: relativePath, content: readFileSync(path, "utf8") }, { apply: false })).toBe("")
    }
  })

  test("reports nothing when an existing test file is edited", async () => {
    for (const path of sourceFiles(join(REPO, "tests")).filter((path) => path.endsWith("Should.cs"))) {
      const relativePath = relative(REPO, path).replace(/\\/g, "/")

      expect(await notes(repo, "edit", { filePath: relativePath, oldString: "", newString: "// probe" }, { apply: false })).toBe("")
    }
  })
})
