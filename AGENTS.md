# AGENTS.md

Notes for AI coding agents working in this repository.

## Layout

OtherMonad is a .NET library shipped as three NuGet packages. All of them put their types in the single namespace `OtherMonad`.

| Project | Provides | Project references |
|---|---|---|
| `src/OtherMonad.Maybe` | `Maybe<TSource>` (a value or `None`), plus the `Deferred<T>` and `DeferredTask<T>` delegates | none |
| `src/OtherMonad.Either` | `Either<TLeft, TRight>` and `IEither<,>`; `Left` is failure, `Right` is success | none |
| `src/OtherMonad.Result` | `Result<T>` and `IResult<>`: `Either<Exception, T>` exposed as `Ok` / `Err`, with implicit conversions to and from `Either<Exception, T>` | `OtherMonad.Either` |

- `tests/OtherMonad.<Type>.Tests`: one xunit.v3 project per package.
- `benchmarks/OtherMonad.Benchmarks`: BenchmarkDotNet console app that compares against LanguageExt, CSharpFunctionalExtensions and Optional. CI compiles it but never runs it.
- The solution file is `OtherMonad.slnx`. Every project targets `net8.0;net9.0;net10.0` (set in `Directory.Build.props`).

## Commands

- Build everything: `dotnet build OtherMonad.slnx`
- Run all tests on one framework: `dotnet test OtherMonad.slnx -f net10.0`
  - A bare `dotnet test` runs each test project once per target framework, so it fails on a machine that lacks any of the .NET 8, 9 or 10 runtimes. That failure prints `You must install or update .NET` and is not caused by your change.
- Run one test class or one test method: `dotnet test tests/OtherMonad.Result.Tests -f net10.0 --filter "FullyQualifiedName~ResultLinqShould"` (use the method name for a single test).
- Run the tests for one operation: every test class carries `[Trait("<Type>", "<Operation>")]`, for example `dotnet test OtherMonad.slnx -f net10.0 --filter "Maybe=Match"`.
  - The filter must be exactly `TraitName=Value` (read the value from the `[Trait]` attribute). `Trait~Maybe` and `Category=...` match nothing.
  - A filter that matches nothing still exits 0 and prints `No test matches the given testcase filter`, so check the `Total:` count in the summary.
  - Do not filter on namespaces: test namespaces differ from file to file (`Monads.Maybe.Tests`, `OtherMonad.Tests`, `Monads.Result.Tests`, and others).
- Benchmarks: `dotnet run -c Release -f net10.0 --project benchmarks/OtherMonad.Benchmarks -- --list flat` lists every benchmark; replace `--list flat` with `--filter "*<ClassName>*"` to run a subset, and add `--job dry` for a quick unmeasured run. `dotnet run` fails without `-f` because the project is multi-targeted.

## CI

`.github/workflows/dotnet.yml` runs on pushes and pull requests targeting `main`: `dotnet test` on all three frameworks with the .NET 10 SDK, then a SonarCloud scan with coverage. There is no `global.json`, so a local build can use a different SDK than CI.

## Conventions

- **Type layout**: each package has a `readonly struct` core with a nested `Create` struct for factories (`Result<T>.Create.Ok(...)`) and a `static partial class` of the same name (`Maybe`, `Either`, `Result`) that holds the extension methods, one operation per file (`Result.Bind.cs`, `Result.Linq.cs`). `Maybe` adds deferred overloads in `<Operation>.Defer.cs` files.
- **Async overloads**: they keep the sync method name (`Bind`, `Map`, `Match`, `OrElse`) and take a delegate with a `CancellationToken` parameter plus a trailing `CancellationToken` argument. There are no `*Async` method names.
- **Null arguments**: check delegate arguments with `ArgumentNullException.ThrowIfNull` and add a matching `GivenNull...ThrowArgumentNullException` test.
- **Lowest target**: public code must compile for `net8.0`, so do not use APIs that only exist in later runtimes.
- **Package versions**: all versions live in `Directory.Packages.props`; `PackageReference` entries carry no `Version`.
- **Project names drive `Directory.Build.props`**: `*.Tests` projects get the xunit packages automatically, and `*.Benchmarks` projects are excluded from packaging and from the AOT analyzers. The library projects build with the AOT, trim and single-file analyzers enabled.
- **Style**: `.editorconfig` is enforced during the build. `using` directives outside the namespace (IDE0065) and private fields without the `_` prefix (IDE1006) are build errors. Existing code uses file-scoped namespaces.
- **Tests**: classes are named `<Type><Operation>Should` and methods `Given<Condition>When<Action><Outcome>`, with one class file per operation and its `[Trait]`. Pass `TestContext.Current.CancellationToken` to async overloads.
- **Docs**: each package's `src/OtherMonad.<Type>/README.md` is packed into its NuGet package. A public API change updates that file and the quick-overview list in the root `README.md`.
- **Commits**: Conventional Commits (`feat:`, `fix:`, `docs(<type>):`, `chore:`, `test:`). Changes reach `main` through pull requests from `feature/*` branches.
- **Releases are not scripted**: a build packs the three library projects as version 1.0.0 (no version is set in the repo), and there is no release workflow or git tag. Ask before publishing.

## AI workflow

- **Public API change**: load the `api-change` skill and follow it.
- **Tests for one operation**: delegate to the `test-author` agent. It can only edit files under `tests/`.
- **Before handing off a change**: run `/verify` (build and all tests) and `/review` (an independent check by the `api-reviewer` agent).
- **Guard hook**: the project plugin keeps .NET CLI output in English, blocks `nuget push`, forced or deleting pushes that affect `main`, and deletes of the top-level repository directories, and it appends convention hints after edits.
- The components of this setup and the way to validate them are described in `docs/AI-ENGINEERING.md`.

## Known state

The build reports pre-existing warnings (`CS1718`, `CS8600`, `CS8604`, `CS8620`, `CS8765`, `xUnit1051`); warnings are not treated as errors.
