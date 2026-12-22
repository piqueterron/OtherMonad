---
description: Run the OtherMonad quality gate (build every target framework, run all tests on net10.0) and report new warnings. Does not edit files.
---

Run the repository's verification gate as described below. Do not modify any file and do not fix what you find: report it.

1. Build everything with `dotnet build OtherMonad.slnx`. Record the exit code.
2. List every warning whose code is not in the pre-existing list in the "Known state" section of `AGENTS.md`. Give the code, the file and the line for each.
3. Run `dotnet test OtherMonad.slnx -f net10.0`. Always keep `-f`: a run without it needs every .NET runtime the solution targets. Confirm that each of the three test projects prints `Passed!`, and note its `Total:` count.
4. Run `git status --short` and report files that are not part of the intended change, such as `bin`, `obj`, `*.nupkg`, `BenchmarkDotNet.Artifacts` or `TestResults`.

Report in this form:

- Verdict: `PASS` or `FAIL`.
- Build: the exit code and the new warnings, if any.
- Tests: one line per test project with its passed, failed and total counts.
- Stray files, if any.
- A failure that the current change did not cause: say so and show the evidence, for example the `You must install or update .NET` message of a missing runtime.
