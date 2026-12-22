---
name: api-change
description: Use when adding or changing public API in OtherMonad, that is any operation, overload or factory of Maybe, Either or Result, including its async and deferred variants. Covers the implementation file, null guards, XML documentation, the matching tests, the trait filter and the package and root README updates. Triggers include add an operation, add an overload, change a signature, new combinator, deferred variant and LINQ query syntax support.
---

# Change the public API of Maybe, Either or Result

The repository facts needed while working (build and test commands, the trait filter, target frameworks, conventions) are in `AGENTS.md`. This skill adds the procedure for one kind of change: anything that alters the public API.

## 1. Scope the change

- Decide which of the three types get the change and which variants it needs: sync, async, and for `Maybe` also the deferred variant that lives in a `<Operation>.Defer.cs` file.
- A change is public when it adds, removes or renames a member; changes a signature, a type parameter, a delegate shape or a parameter order; changes null handling, the exception thrown for a null argument, an implicit conversion or equality; or changes how a failure state behaves.
- Read the file that will hold the change and the files that hold the same operation for the other two types. The three types are kept consistent in naming and parameter order.
- Read the test file that covers the operation and the "Complete API" section of the README of each affected package.

## 2. Implement

Put the member in the `static partial class` of its type, in `src/OtherMonad.<Type>/<Type>.<Operation>.cs`. Use the signatures in `src/OtherMonad.Result/Result.Bind.cs` and `src/OtherMonad.Either/Either.Map.cs` as the template. `Rename` below stands for the new operation:

```csharp
/// <summary>
/// Applies a transformation to the value in the Ok (success) state.
/// </summary>
/// <typeparam name="T">The success type of the source.</typeparam>
/// <typeparam name="TResult">The success type of the result.</typeparam>
/// <param name="source">The instance to transform.</param>
/// <param name="selector">A function applied to the value.</param>
/// <returns>The transformed instance.</returns>
/// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
public static Result<TResult> Rename<T, TResult>(
    this Result<T> source,
    Func<T, Result<TResult>> selector)
{
    ArgumentNullException.ThrowIfNull(selector);

    // Implementation.
}

/// <summary>
/// Asynchronously applies a transformation to the value in the Ok (success) state.
/// </summary>
/// <typeparam name="T">The success type of the source.</typeparam>
/// <typeparam name="TResult">The success type of the result.</typeparam>
/// <param name="source">The instance to transform.</param>
/// <param name="selector">An async function applied to the value.</param>
/// <param name="cancellation">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
/// <returns>A task that represents the asynchronous operation.</returns>
/// <exception cref="ArgumentNullException">Thrown when <paramref name="selector"/> is <see langword="null"/>.</exception>
public static async Task<Result<TResult>> Rename<T, TResult>(
    this Result<T> source,
    Func<T, CancellationToken, Task<Result<TResult>>> selector,
    CancellationToken cancellation = default)
{
    ArgumentNullException.ThrowIfNull(selector);

    // Implementation.
}
```

Rules for the implementation:

- The async overload keeps the name of the sync method. There are no `*Async` method names.
- The null check is the first statement and covers every delegate argument.
- A failure state (`None`, `Left`, `Err`) skips the selector and passes the failure value through unchanged. For `Either` and `Result` the same exception or `Left` instance is kept.
- `ConfigureAwait(false)` is used in the async members of `Either` and `Result`. The deferred `Maybe` files do not use it consistently, so follow the file you are editing.
- Public code must compile for `net8.0`. Do not use an API that only exists in a later runtime.
- Write XML documentation for every new public member: `<summary>`, one `<param>` per parameter, `<returns>`, and `<exception cref="ArgumentNullException">` when a null argument is rejected.
- Keep `using` directives inside the namespace and use a file-scoped namespace. The build fails otherwise.

## 3. Tests

Put the tests in `tests/OtherMonad.<Type>.Tests/<Type><Operation>Should.cs`. Copy the `namespace` line from an existing file of the same test project, because the projects do not share one namespace.

```csharp
[Trait("Result", "Rename")]
public class ResultRenameShould
{
    [Fact]
    public void GivenOkWhenRenameIsAppliedReturnTransformedOk()
    {
        var source = Result<int>.Create.Ok(21);

        var result = source.Rename(value => Result<int>.Create.Ok(value * 2));

        Assert.True(result.IsOk);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void GivenErrWhenRenameIsAppliedPropagateErrorAndDoNotInvokeSelector()
    {
        var error = new InvalidOperationException("boom");
        var selectorInvoked = false;
        var source = Result<int>.Create.Err(error);

        var result = source.Rename(value =>
        {
            selectorInvoked = true;
            return Result<int>.Create.Ok(value * 2);
        });

        Assert.True(result.IsErr);
        Assert.Same(error, result.Error);
        Assert.False(selectorInvoked);
    }

    [Fact]
    public void GivenNullSelectorWhenRenameIsAppliedThrowArgumentNullException()
    {
        var source = Result<int>.Create.Ok(21);

        Assert.Throws<ArgumentNullException>(() => source.Rename<int, int>(null!));
    }

    [Fact]
    public async Task GivenOkWhenRenameIsAppliedAsyncReturnTransformedOk()
    {
        var source = Result<int>.Create.Ok(21);

        var result = await source.Rename(
            (value, ct) => Task.FromResult(Result<int>.Create.Ok(value * 2)),
            TestContext.Current.CancellationToken);

        Assert.Equal(42, result.Value);
    }
}
```

Rules for the tests:

- One class per operation with a `[Trait("<Type>", "<Operation>")]` attribute. When you extend an existing file, keep its trait value.
- Method names follow `Given<Condition>When<Action><Outcome>`.
- Cover the value case, the failure case (the selector is not invoked), one `ArgumentNullException` test per delegate argument, and for async overloads that the cancellation token reaches the delegate.
- Pass `TestContext.Current.CancellationToken` to async overloads.
- Never delete or weaken an existing assertion to make a change pass.

## 4. Document the change

- `src/OtherMonad.<Type>/README.md`: add or update a section under "Complete API" with the signature list and one example. This file is shipped inside the NuGet package.
- Root `README.md`: list a new operation in the quick overview of its type. Put a usage pattern that is worth showing separately under "Advanced Scenarios".

## 5. Verify

1. `dotnet build OtherMonad.slnx` exits 0 with no warning outside the pre-existing list in `AGENTS.md`.
2. `dotnet test OtherMonad.slnx -f net10.0 --filter "<Type>=<Operation>"` reports `Passed!` with a `Total:` count above 0. `No test matches the given testcase filter` means the filter is wrong.
3. `dotnet test OtherMonad.slnx -f net10.0` passes for all three test projects.
4. Have the result checked by the `api-reviewer` agent, or run `/review`.

## 6. New dependencies or projects

- A new package version goes into `Directory.Packages.props`. The `PackageReference` entry carries no `Version`.
- A new project is named `*.Tests` or `*.Benchmarks`, because `Directory.Build.props` applies its settings by project name, and it is added to `OtherMonad.slnx`.

## Delegation

The tests for an operation can be delegated to the `test-author` agent, which can only edit files under `tests/`.
