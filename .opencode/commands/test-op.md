---
description: Run the tests of one operation and confirm that the filter matched, given the type and the operation as arguments, for example /test-op Maybe Match. Does not edit files.
---

Run the tests of one operation with its trait filter. Do not modify any file.

Arguments: `$ARGUMENTS`

1. The first argument is the trait name, which is the type: `Maybe`, `Either` or `Result`. The second argument is the trait value exactly as written in the test class's `[Trait]` attribute. A value can contain a slash, for example `Bind/Map/OrElse`.
2. If an argument is missing, or no `[Trait]` attribute in `tests/` has that name and value, say so, list the attributes that exist, and stop.
3. Run `dotnet test OtherMonad.slnx -f net10.0 --filter "<TraitName>=<TraitValue>"`.
4. Check the result: `No test matches the given testcase filter` for every test project means the filter matched nothing and the run proved nothing, even though the exit code is 0. On a successful run exactly one test project prints `Passed!` with a `Total:` count above 0.
5. Report the command, the `Total:` count and every failed test with its message.
