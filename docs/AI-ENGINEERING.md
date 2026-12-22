# AI engineering setup

This document describes the OpenCode configuration kept in this repository: what each part does, when it runs, how to extend it and how to check that it still works.

The setup targets OpenCode 1.18.x and was built and verified against 1.18.18. It uses only files that OpenCode discovers on its own, so there is no `opencode.json`.

## Architecture

Each kind of information has one place:

| Kind of information | Where it lives | When it is loaded |
|---|---|---|
| Facts about the repository: commands, test filters, conventions | `AGENTS.md` | At the start of every session |
| The procedure for a recurring kind of change | `.opencode/skills/<name>/SKILL.md` | On demand, when a request matches the description of the skill |
| An isolated role with its own permissions | `.opencode/agents/<name>.md` | When an agent delegates work to it |
| A fixed entry point for a repeated check | `.opencode/commands/<name>.md` | When a user types `/<name>` |
| Automatic behaviour | `.opencode/plugins/othermonad-guard.ts` | At start-up, and then on every matching tool call |

The primary agent stays the one configured in the global OpenCode setup of the user. The project adds roles to delegate to. It replaces no built-in agent and pins no model.

## Agents

| Agent | Can edit | Can run without asking | Use it for |
|---|---|---|---|
| `api-reviewer` | Nothing | `dotnet build`, `dotnet test` and read-only `git` commands | An independent check of a change against the repository rules, before the change is handed off |
| `test-author` | Files whose path contains `tests` | `dotnet build`, `dotnet test`, `git diff`, `git status` | Writing or extending the tests of one operation |

Both are subagents. Start them with the task tool and set `subagent_type` to the agent name. Tell them the scope and the intent of the change.

- `api-reviewer` returns a verdict, `PASS` or `FAIL`, and one entry per finding: severity, file and line, the rule and the evidence.
- `test-author` reports the files it changed and the `Total:` count of its test run. A defect it finds in `src/` is reported, not fixed.

The permission rules list the broad rule first and the narrow rule last, because the last matching rule decides.

## Skill

`api-change` is the procedure for any change to the public API of `Maybe`, `Either` or `Result`:

1. Scope the change.
2. Implement it, with the sync and async signatures as a template.
3. Write the tests, with a test class as a template.
4. Update the package README and the root README.
5. Verify.
6. Add dependencies or projects when the change needs them.

OpenCode offers the skill when a request matches its description. An agent can also load it by name.

## Commands

| Command | What it does |
|---|---|
| `/verify` | Builds the solution, lists warnings outside the pre-existing list in `AGENTS.md`, runs all tests on `net10.0` and reports stray files. It edits nothing. |
| `/test-op <Type> <Operation>` | Runs the tests of one operation with the trait filter and confirms that the filter matched. |
| `/review [range]` | Has the `api-reviewer` agent review the uncommitted changes, or a commit range, and reports the findings without fixing them. |

## Hooks

All hooks live in `.opencode/plugins/othermonad-guard.ts`. OpenCode loads that file at start-up because of its location in `.opencode/plugins/`.

| Hook | Runs | Behaviour |
|---|---|---|
| `shell.env` | Before every shell command | Sets `DOTNET_CLI_UI_LANGUAGE` to `en-US` when neither the hook environment nor the OpenCode process defines the variable. Test summaries then contain the English markers quoted in `AGENTS.md`. |
| `tool.execute.before` | Before every `bash` call | Fails the call with a reason when one statement does any of the following: publish a package (`nuget push`, including after `dotnet nuget`); force or delete a push that names `main`, or force a push of any kind while `main` is checked out; delete `.git`, `.github`, `src`, `tests`, `benchmarks` or the repository root. Removing `bin` and `obj` folders stays allowed. |
| `tool.execute.after` | After every `edit` or `write` of a `.cs`, `.csproj`, `.props` or `.editorconfig` file | Appends hints to the tool output: a test class without `[Trait]`; an added `#pragma warning disable`; an added `NoWarn` entry or a silenced diagnostic severity; a `PackageReference` with a `Version`; a public member in `src/` without XML documentation. A hint is given only for text the edit added. |

Limits of the hooks:

- The command guard compares the command text with patterns. It catches the usual mistakes. A command spelled differently can get past it, so it is not a security boundary.
- The guard applies to commands that agents run. It does not affect a terminal of your own.
- The hints are advisory and never block an edit.
- There is no switch to turn one rule off. To disable the plugin, move its file out of `.opencode/plugins/` and restart OpenCode.

## Configuration structure

```text
AGENTS.md
docs/AI-ENGINEERING.md
.opencode/
  agents/
    api-reviewer.md
    test-author.md
  commands/
    review.md
    test-op.md
    verify.md
  plugins/
    othermonad-guard.ts
  skills/
    api-change/
      SKILL.md
  tests/
    othermonad-guard.test.ts
```

## Extending the setup

- **Agent**: add `.opencode/agents/<name>.md`. The frontmatter needs `description` and `mode: subagent`; the body is the prompt. Before choosing a name, run `opencode agent list`: a name already used there is taken.
- **Skill**: add `.opencode/skills/<name>/SKILL.md`. The `name` in the frontmatter must equal the folder name, and the `description` must say what the skill does and when to use it.
- **Command**: add `.opencode/commands/<name>.md`. The frontmatter needs `description`. The body is the prompt, in which `$ARGUMENTS` is replaced by everything typed after the command and `$1`, `$2` by single arguments. Keep a `description` free of a colon followed by a space: in the YAML frontmatter such a colon ends the value, and the command then loses its description.
- **Hook**: change `othermonad-guard.ts`, extend `othermonad-guard.test.ts` for the new behaviour and run the checks listed below. Put no other `.ts` or `.js` file into `.opencode/plugins/`, because OpenCode loads every file there as a plugin.

OpenCode reads its configuration at start-up. Restart it after adding or changing any of these files.

## Validating and troubleshooting

These checks need no model session:

| Check | Command and expected result |
|---|---|
| Plugin behaviour | `bun test ./.opencode/tests/othermonad-guard.test.ts` ends with `0 fail`. The leading `./` is required: without it Bun treats the argument as a name filter and finds no test. |
| Agents discovered | `opencode agent list` lists `api-reviewer` and `test-author`. |
| Settings of an agent | `opencode debug agent api-reviewer` shows the parsed configuration of the agent. |
| Skill discovered | `opencode debug skill` lists an entry named `api-change`. |
| Plugin found by OpenCode | `opencode debug config` prints the resolved configuration. Its plugin list names `.opencode/plugins/othermonad-guard.ts` with a `file://` path. |
| Commands discovered | Start a local server with `opencode serve --hostname 127.0.0.1 --port <port>`, request `http://127.0.0.1:<port>/command` and look for `verify`, `test-op` and `review` with their descriptions. Stop the server afterwards. |

The type check of the plugin is not part of the repository, because the repository has no TypeScript installation. To run it, create a temporary `tsconfig.json` outside the repository that lists the plugin under `files` and maps `@opencode-ai/plugin` to the type file of the installed version. That file is `node_modules/@opencode-ai/plugin/dist/index.d.ts` inside the OpenCode configuration directory, which `opencode debug paths` prints. Then run `bun x tsc -p <path to the tsconfig.json>`.

When OpenCode does not start after a change to these files, start it with `OPENCODE_DISABLE_PROJECT_CONFIG=1` set, correct the file and restart without the variable.

The plugin uses the plugin interface of OpenCode 1.18.x. The documentation on opencode.ai describes a newer version with different configuration keys. This setup avoids those keys, but the hooks should be checked again after a major upgrade of OpenCode.

## Dependencies

- OpenCode 1.18.x.
- Bun, only for the plugin tests. Bun 1.3.14 was used.
- A .NET SDK that can build `net8.0;net9.0;net10.0`, and the .NET 10 runtime for the test commands. SDK 11.0.101 was used.
- The plugin installs no packages: its only import is a type import from `@opencode-ai/plugin`.
