import type { Plugin, PluginInput } from "@opencode-ai/plugin"

/**
 * OtherMonad project guard.
 *
 * Hooks used (OpenCode 1.18.x plugin API; handlers mutate `output` in place):
 *  - shell.env:            keep .NET CLI output in English so test summaries are parseable
 *  - tool.execute.before:  block commands that are irreversible for this repository
 *  - tool.execute.after:   append convention hints after a file is edited or written
 *
 * This file is auto-discovered: OpenCode loads every *.ts file in .opencode/plugins/.
 * It must not throw during start-up, and only `tool.execute.before` may throw on purpose
 * (a thrown error is how a hook blocks a tool call and explains the reason to the model).
 *
 * The plugin deliberately uses nothing beyond the `@opencode-ai/plugin` types: the
 * repository has no package.json or node_modules, so no other import would resolve.
 */

type Shell = PluginInput["$"]

// Minimal local declarations: the real `process` and `console` are provided by the Bun
// runtime, and declaring them here avoids depending on @types/node or bun-types.
declare const process: { env: Record<string, string | undefined> }
declare const console: { error(...data: unknown[]): void }

const TAG = "[OtherMonad guard]"

/** Environment variable that selects the .NET CLI output language. */
const CLI_LANGUAGE = "DOTNET_CLI_UI_LANGUAGE"

/** Top-level directories a delete command must never target. */
const PROTECTED_TARGETS = [".git", ".github", "src", "tests", "benchmarks"]

/** Files checked by the edit hints: C# sources, project files and .editorconfig. */
const HINT_FILES = /(\.(cs|csproj|props)|(^|[\\/])\.editorconfig)$/i

const EDIT_TOOLS = new Set(["edit", "write"])

/** Command names that delete files or directories (PowerShell, cmd and POSIX variants). */
const DELETE_COMMANDS = new Set(["rm", "rmdir", "rd", "del", "erase", "ri", "remove-item"])

/** Parameters of Remove-Item whose value is the path to delete. */
const PATH_PARAMETERS = new Set(["-path", "-literalpath"])

/**
 * Splits a shell command into individual statements.
 *
 * Both PowerShell and POSIX shells separate statements with `;`, `|`, `&` or a new line.
 * Splitting on all of them is an approximation: a separator inside a quoted string is
 * split too, which can only make the guard miss a statement, never block a safe one.
 */
function statements(command: string): string[] {
  return command
    .split(/[;|&\n]+/)
    .map((statement) => statement.trim())
    .filter((statement) => statement.length > 0)
}

/** Removes surrounding quotes, trailing commas and leading `./`, and normalises slashes. */
function normalisePath(value: string): string {
  return value
    .replace(/^[|"']+|[|"']+$/g, "")
    .replace(/,+$/, "")
    .replace(/\\/g, "/")
    .replace(/^(\.\/)+/, "")
    .replace(/\/+$/, "")
    .toLowerCase()
}

/**
 * True when a path is exactly a protected directory (relative or absolute).
 *
 * Anything below a protected directory is deliberately accepted: removing bin/ or obj/
 * inside it is a normal clean-up.
 */
function matchesTarget(candidate: string, target: string, root: string): boolean {
  return candidate === target || candidate === `${root}/${target}`
}

/**
 * Returns the protected directory a delete statement targets, or undefined.
 *
 * The first token must be a delete command; every later token that is not a switch is
 * treated as a path.
 */
function protectedDeleteTarget(statement: string, root: string): string | undefined {
  const tokens = statement.split(/\s+/).filter((token) => token.length > 0)
  if (tokens.length < 2) return undefined

  const executable = normalisePath(tokens[0]).split("/").pop()!.replace(/\.exe$/, "")
  if (!DELETE_COMMANDS.has(executable)) return undefined

  const paths: string[] = []
  for (let index = 1; index < tokens.length; index++) {
    const token = tokens[index]
    if (PATH_PARAMETERS.has(token.toLowerCase())) {
      const value = tokens[index + 1]
      if (value !== undefined) paths.push(value)
      index++
      continue
    }
    if (token.startsWith("-") || token.startsWith("/")) continue
    paths.push(token)
  }

  for (const path of paths) {
    const candidate = normalisePath(path)
    const isRoot =
      candidate === "" ||
      candidate === "." ||
      candidate === root ||
      candidate === `${root}/.`
    if (isRoot || candidate === "*" || candidate === `${root}/*`) return path
    for (const target of PROTECTED_TARGETS) {
      if (matchesTarget(candidate, target, root)) return path
    }
  }
  return undefined
}

/** True when a `git push` statement rewrites history or deletes a remote branch. */
function isDestructivePush(statement: string): boolean {
  const forceFlag = /(^|\s)(--force|--force-with-lease(=\S*)?|-f)(\s|=|$)/.test(statement)
  const deleteFlag = /(^|\s)(--delete|-d)(\s|=|$)/.test(statement)
  // `git push origin +main` and `git push origin :main` are the short forms.
  const shortForm = /(^|\s)[+:][\w./-]+/.test(statement)
  return forceFlag || deleteFlag || shortForm
}

/** True when `main` appears as a whole word, for example as `main`, `+main`, `:main` or `refs/heads/main`. */
function mentionsMain(statement: string): boolean {
  return /\bmain\b/.test(statement)
}

/**
 * Explains why a shell command is blocked, or returns undefined when it may run.
 *
 * This is a guard against ordinary mistakes by an agent, not a security boundary:
 * an unusual spelling of a command can still get past these patterns.
 */
function blockReason(command: string, branch: string | undefined, root: string): string | undefined {
  const normalisedRoot = normalisePath(root)
  for (const statement of statements(command)) {
    if (/\b(dotnet\s+nuget|nuget(\.exe)?)\s+push\b/i.test(statement)) {
      return `${TAG} Blocked a "nuget push" command. Publishing to NuGet is not scripted in this repository and must not be run by an agent. Ask the user to publish from their own terminal.`
    }

    if (/^git(\.exe)?\s+push(\s|$)/i.test(statement)) {
      const onMain = branch === "main" || mentionsMain(statement)
      if (onMain && isDestructivePush(statement)) {
        return `${TAG} Blocked a forced or deleting "git push" that affects main. Changes reach main only through pull requests from feature branches. If the user explicitly asked for this command, ask them to run it from their own terminal.`
      }
    }

    const target = protectedDeleteTarget(statement, normalisedRoot)
    if (target !== undefined) {
      return `${TAG} Blocked a delete command that targets "${target}", a protected repository directory. Only remove build output such as bin/ and obj/, or ask the user before removing anything else.`
    }
  }
  return undefined
}

/** A public member line in a C# file that has no XML documentation directly above it. */
type UndocumentedMember = { line: number; text: string }

/**
 * Lists public members (lines with `public` and a parameter list) without XML docs.
 *
 * The preceding lines that are attributes or blank are skipped, so a documented member
 * preceded by `[MethodImpl(...)]` is still recognised as documented. Type declarations
 * (class, struct, interface, enum, delegate, record) are excluded: they are usually
 * documented on purpose in this repository and are reviewed by the api-reviewer agent.
 */
function undocumentedMembers(content: string): UndocumentedMember[] {
  const lines = content.split(/\r?\n/)
  const result: UndocumentedMember[] = []

  for (let index = 0; index < lines.length; index++) {
    const line = lines[index]
    const opening = line.indexOf("(")
    if (!/^\s*public\s/.test(line) || opening < 0) continue
    if (/\b(class|struct|interface|enum|delegate|record)\b/.test(line.slice(0, opening))) continue

    let previous = index - 1
    while (previous >= 0 && (/^\s*$/.test(lines[previous]) || /^\s*\[/.test(lines[previous]))) {
      previous--
    }
    if (previous < 0 || !/^\s*\/\//.test(lines[previous])) {
      result.push({ line: index + 1, text: line.trim() })
    }
  }
  return result
}

/**
 * Convention hints for a file that was just edited or written.
 *
 * `added` is the text the tool wrote (the whole file for a write, the replacement for an
 * edit). Only text that was added is reported, so an existing suppression in a file does
 * not produce a hint on every later edit of that file.
 *
 * Every rule here catches something the build does not: build failures are already
 * reported by the compiler and need no hint.
 */
function hintsFor(relativePath: string, content: string, added: string): string[] {
  const hints: string[] = []

  if (
    relativePath.startsWith("tests/") &&
    /Should\.cs$/i.test(relativePath) &&
    !/\[Trait\(/.test(content) &&
    /\bclass\s+\w+Should\b/.test(content)
  ) {
    hints.push(
      `The test class in "${relativePath}" has no [Trait("<Type>", "<Operation>")] attribute. Every <Type><Operation>Should class carries one, and the tests for an operation can only be run on their own through that attribute.`,
    )
  }

  if (/#\s*pragma\s+warning\s+disable/.test(added)) {
    hints.push(
      `A "#pragma warning disable" was added. Warnings in this repository are fixed at the cause, not suppressed. If the warning is pre-existing and unrelated to the change, report it instead.`,
    )
  }

  if (/\bNoWarn\b/.test(added) || /dotnet_diagnostic\.[\w.]+\.severity\s*=\s*(none|silent)\b/i.test(added)) {
    hints.push(
      `A warning suppression ("NoWarn" or a "none"/"silent" diagnostic severity) was added. Warnings in this repository are fixed at the cause, not suppressed. If the warning is pre-existing and unrelated to the change, report it instead.`,
    )
  }

  if (/<PackageReference\b[^>]*\bVersion\s*=/i.test(added) || /<PackageReference\b[^>]*>\s*<Version\b/i.test(added)) {
    hints.push(
      `A PackageReference carries a Version. All versions live in Directory.Packages.props (central package management); add the version there and leave the PackageReference without one.`,
    )
  }

  if (relativePath.startsWith("src/")) {
    const missing = undocumentedMembers(content).filter((member) => added.includes(member.text))
    for (const member of missing.slice(0, 3)) {
      hints.push(
        `Line ${member.line} of "${relativePath}" declares a public member without XML documentation above it: ${member.text}. Every public member in src/ carries <summary>, <param>, <returns> and <exception> documentation.`,
      )
    }
  }

  return hints
}

/** New text written by an edit tool; the tool versions differ in the argument name. */
function editedText(args: Record<string, unknown>): string | undefined {
  for (const key of ["newString", "newText", "content"]) {
    const value = args[key]
    if (typeof value === "string") return value
  }
  return undefined
}

/**
 * Locates the edited file and returns its path relative to the repository root together
 * with its current content. Relative paths are resolved against the worktree first.
 */
async function locate(
  shell: Shell,
  roots: string[],
  filePath: string,
): Promise<{ relativePath: string; content: string } | undefined> {
  const file = filePath.replace(/\\/g, "/")
  const candidates = file.includes(":/") || file.startsWith("/")
    ? [file]
    : [...roots.map((root) => `${root}/${file}`), file]

  for (const candidate of candidates) {
    const output = await shell`cat ${candidate}`.quiet().nothrow()
    if (output.exitCode !== 0) continue
    for (const root of roots) {
      if (candidate.toLowerCase().startsWith(`${root.toLowerCase()}/`)) {
        return { relativePath: candidate.slice(root.length + 1), content: output.text() }
      }
    }
    return { relativePath: file, content: output.text() }
  }
  return undefined
}

/** Current git branch name of the repository, or undefined when it cannot be determined. */
async function currentBranch(shell: Shell, root: string): Promise<string | undefined> {
  try {
    const output = await shell`git symbolic-ref --short HEAD`.cwd(root).quiet().nothrow()
    const name = output.text().trim()
    return output.exitCode === 0 && /^[\w./-]+$/.test(name) ? name : undefined
  } catch {
    return undefined
  }
}

const OtherMonadGuard: Plugin = async ({ directory, worktree, $ }) => {
  const roots = [worktree, directory]
    .filter((root): root is string => typeof root === "string" && root.length > 0)
    .map((root) => root.replace(/\\/g, "/").replace(/\/+$/, ""))
  const uniqueRoots = [...new Set(roots)]

  return {
    "shell.env": async (_input, output) => {
      // AGENTS.md quotes the English summaries of dotnet test. Respect a language that is
      // already configured, otherwise the agent's checks for those summaries would fail.
      if (output.env[CLI_LANGUAGE] === undefined && process.env[CLI_LANGUAGE] === undefined) {
        output.env[CLI_LANGUAGE] = "en-US"
      }
    },

    "tool.execute.before": async (input, output) => {
      if (input.tool !== "bash") return
      const command: unknown = output.args?.command
      if (typeof command !== "string" || command.length === 0) return

      const root = uniqueRoots[0]
      if (root === undefined) return

      let branch: string | undefined
      if (statements(command).some((statement) => /^git(\.exe)?\s+push(\s|$)/i.test(statement))) {
        branch = await currentBranch($, root)
      }

      const reason = blockReason(command, branch, root)
      if (reason !== undefined) throw new Error(reason)
    },

    "tool.execute.after": async (input, output) => {
      if (!EDIT_TOOLS.has(input.tool)) return
      try {
        const args: Record<string, unknown> = input.args ?? {}
        const filePath: unknown = args.filePath
        if (typeof filePath !== "string" || !HINT_FILES.test(filePath)) return

        const location = await locate($, uniqueRoots, filePath)
        if (location === undefined) return

        // A write replaces the whole file, so the content the tool wrote is the file content.
        const content = input.tool === "write" && typeof args.content === "string" ? args.content : location.content
        const added = editedText(args) ?? content
        const hints = hintsFor(location.relativePath, content, added)
        if (hints.length === 0) return

        const notes = hints.map((hint) => `- ${hint}`).join("\n")
        output.output = `${output.output}\n\n${TAG} Convention hints (the build does not report these):\n${notes}`
      } catch (error) {
        // Hints are advisory: a failed hint check must never fail the edit itself.
        console.error(`${TAG} hint check failed:`, error)
      }
    },
  }
}

export default OtherMonadGuard
