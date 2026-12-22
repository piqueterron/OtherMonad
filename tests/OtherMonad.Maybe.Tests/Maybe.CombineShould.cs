namespace OtherMonad.Maybe.Tests;

[Trait("Maybe", "Combine")]
public class MaybeCombineShould
{
    [Fact]
    public void GivenTwoMaybesOfIntWhenCombineReturnSumBoth()
    {
        var expected = 5;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenMaybeWithValueAndNoneWhenCombineThenReturnsNone()
    {
        Maybe<int> @object1 = 2;
        var @object2 = Maybe<int>.None;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2);

        Assert.False(result.HasValue);
    }

    [Fact]
    public void GivenTwoMaybesOfIntWhenCombineReturnSumEqualsSix()
    {
        var expected = 6;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;
        Maybe<int> @object3 = 1;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2)
            .Combine(@object3, (obj1, obj2) => obj1 + obj2);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenTwoMaybesOfIntWhenTrycombineThrowExceptionReturnDeafult()
    {
        var expected = -1;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var result = @object1.TryCombine(@object2, (obj1, obj2) => throw new Exception(), () => expected);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenTwoMaybesOfIntWhenCombineDeferReturnSumBoth()
    {
        var expected = 6;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer(x => x + 1);

        var comb = defer1.CombineDefer(@object2, (obj1, obj2) => obj1 + obj2);

        var result = comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenTwoDeferredMaybesOfIntWhenCombineDeferReturnSumBoth()
    {
        var expected = 7;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer(x => x + 1);
        var defer2 = @object2.MapDefer(x => x + 1);

        var comb = defer1.CombineDefer(defer2, (obj1, obj2) => obj1 + obj2);

        var result = comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public async Task GivenTwoDeferredTaskMaybesOfIntWhenCombineDeferReturnSumBoth()
    {
        var expected = 7;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);
        var defer2 = @object2.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);

        var comb = defer1.CombineDefer(defer2, (obj1, obj2, ct) => Task.FromResult(obj1 + obj2), TestContext.Current.CancellationToken);

        var result = comb();
        var data = await result;

        Assert.True(data.HasValue);
        Assert.Equal(expected, data.Value);
    }

    [Fact]
    public async Task GivenTwoDeferredTaskAndMaybesOfIntWhenCombineDeferReturnSumBoth()
    {
        var expected = 6;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);

        var comb = defer1.CombineDefer(@object2, (obj1, obj2, ct) => Task.FromResult(obj1 + obj2), TestContext.Current.CancellationToken);

        var result = comb();
        var data = await result;

        Assert.True(data.HasValue);
        Assert.Equal(expected, data.Value);
    }

    [Fact]
    public void GivenTwoMaybesOfIntWhenTryCombineDeferReturnSumBoth()
    {
        var expected = 6;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer(x => x + 1);

        var comb = defer1.TryCombineDefer(@object2, (obj1, obj2) => obj1 + obj2, () => 0);

        var result = comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenTwoDeferredMaybesOfIntWhenTryCombineDeferReturnSumBoth()
    {
        var expected = 7;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer(x => x + 1);
        var defer2 = @object2.MapDefer(x => x + 1);

        var comb = defer1.TryCombineDefer(defer2, (obj1, obj2) => obj1 + obj2, () => 0);

        var result = comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenTwoMaybesOfIntWhenTryCombineDeferReturnDefault()
    {
        var expected = "default";

        Maybe<int> @object1 = 2;
        Maybe<string> @object2 = "test";

        var defer1 = @object1.MapDefer(x => x + 1);

        var comb = defer1.TryCombineDefer(@object2, (obj1, obj2) => throw new ApplicationException(), () => expected);

        var result = comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenTwoDeferredMaybesOfIntWhenTryCombineDeferReturnDefault()
    {
        var expected = "default";

        Maybe<int> @object1 = 2;
        Maybe<string> @object2 = "test";

        var defer1 = @object1.MapDefer(x => x + 1);
        var defer2 = @object2.MapDefer(x => x + "1");

        var comb = defer1.TryCombineDefer(defer2, (obj1, obj2) => throw new ApplicationException(), () => expected);

        var result = comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public async Task GivenTwoDeferredTaskMaybesOfIntWhenTryCombineDeferReturnExpected()
    {
        var expected = 6;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);

        var comb = defer1.TryCombineDefer(@object2, (obj1, obj2, ctx) => Task.FromResult(obj1 + obj2), () => Task.FromResult(0), TestContext.Current.CancellationToken);

        var result = comb();

        var data = await result;

        Assert.True(data.HasValue);
        Assert.Equal(expected, data.Value);
    }

    [Fact]
    public async Task GivenTwoDeferredTaskMaybesOfIntWhenTryCombineDeferReturnDefault()
    {
        var expected = 0;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);

        var comb = defer1.TryCombineDefer(@object2, (obj1, obj2, ctx) => throw new ApplicationException(), () => Task.FromResult(0), TestContext.Current.CancellationToken);

        var result = comb();

        var data = await result;

        Assert.True(data.HasValue);
        Assert.Equal(expected, data.Value);
    }

    [Fact]
    public async Task GivenTwoDeferredTaskIntWhenTryCombineDeferReturnExpected()
    {
        var expected = 7;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);
        var defer2 = @object2.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);

        var comb = defer1.TryCombineDefer(defer2, (obj1, obj2, ctx) => Task.FromResult(obj1 + obj2), () => Task.FromResult(0), TestContext.Current.CancellationToken);

        var result = comb();

        var data = await result;

        Assert.True(data.HasValue);
        Assert.Equal(expected, data.Value);
    }

    [Fact]
    public async Task GivenTwoDeferredTaskIntWhenTryCombineDeferReturnDefault()
    {
        var expected = 0;

        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);
        var defer2 = @object2.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);

        var comb = defer1.TryCombineDefer(defer2, (obj1, obj2, ctx) => throw new ApplicationException(), () => Task.FromResult(0), TestContext.Current.CancellationToken);

        var result = comb();

        var data = await result;

        Assert.True(data.HasValue);
        Assert.Equal(expected, data.Value);
    }

    [Fact]
    public void GivenTwoNoneMaybesWhenCombineReturnNone()
    {
        var @object1 = Maybe<int>.None;
        var @object2 = Maybe<int>.None;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2);

        Assert.False(result.HasValue);
        Assert.Equal(Maybe<int>.None, result);
    }

    [Fact]
    public void GivenNoneAndValueWhenCombineThenReturnsNone()
    {
        var @object1 = Maybe<int>.None;
        Maybe<int> @object2 = 3;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2);

        Assert.False(result.HasValue);
    }

    [Fact]
    public void GivenMaybesOfDifferentTypesWhenCombineReturnExpectedResult()
    {
        var expected = "Value: 5";
        Maybe<int> @object1 = 5;
        Maybe<string> @object2 = "Value: ";

        var result = @object1.Combine(@object2, (obj1, obj2) => $"{obj2}{obj1}");

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenMaybesOfValueTypesWhenCombineReturnProduct()
    {
        var expected = 12;
        Maybe<int> @object1 = 3;
        Maybe<int> @object2 = 4;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 * obj2);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenMaybesOfBoolWhenCombineReturnLogicalAnd()
    {
        Maybe<bool> @object1 = true;
        Maybe<bool> @object2 = false;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 && obj2);

        Assert.True(result.HasValue);
        Assert.False(result.Value);
    }

    [Fact]
    public void GivenMaybesWithDefaultValuesWhenCombineReturnExpectedResult()
    {
        Maybe<int> @object1 = 0;
        Maybe<int> @object2 = 0;

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2);

        Assert.True(result.HasValue);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void GivenMaybesOfStructsWhenCombineReturnCombinedStruct()
    {
        var expected = new DummyStruct { Id = 3, Name = "AB" };
        Maybe<DummyStruct> @object1 = new DummyStruct { Id = 1, Name = "A" };
        Maybe<DummyStruct> @object2 = new DummyStruct { Id = 2, Name = "B" };

        var result = @object1.Combine(@object2, (obj1, obj2) => 
            new DummyStruct { Id = obj1.Id + obj2.Id, Name = obj1.Name + obj2.Name });

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenMaybesWhenTryCombineThrowsAndHasDefaultFactoryReturnDefault()
    {
        var expected = -999;
        Maybe<int> @object1 = 5;
        Maybe<int> @object2 = 10;

        var result = @object1.TryCombine(@object2, 
            (obj1, obj2) => throw new InvalidOperationException(), 
            () => expected);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenEmptyStringsWhenCombineReturnConcatenatedEmpty()
    {
        var expected = "";
        Maybe<string> @object1 = "";
        Maybe<string> @object2 = "";

        var result = @object1.Combine(@object2, (obj1, obj2) => obj1 + obj2);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenComplexChainOfCombinesReturnExpectedResult()
    {
        var expected = 24; // (2 + 3) * (1 + 1) = 5 * 2 + 14 = 24
        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;
        Maybe<int> @object3 = 1;
        Maybe<int> @object4 = 1;

        var result = @object1.Combine(@object2, (a, b) => a + b)
            .Combine(@object3.Combine(@object4, (c, d) => c + d), (x, y) => x * y + 14);

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenSelectorReturnsNullWhenCombineReturnNone()
    {
        Maybe<string> @object1 = "test";
        Maybe<string> @object2 = "data";

        var result = @object1.Combine(@object2, (obj1, obj2) => (string?)null);

        Assert.False(result.HasValue);
        Assert.Equal(Maybe<string?>.None, result);
    }

    [Fact]
    public async Task GivenCancellationTokenWhenApplyCombineDeferAsyncUseCancellationToken()
    {
        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;
        var tokenPassed = false;

        var defer = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);
        var comb = defer.CombineDefer(@object2, (obj1, obj2, ct) =>
        {
            tokenPassed = ct == TestContext.Current.CancellationToken;
            return Task.FromResult(obj1 + obj2);
        }, TestContext.Current.CancellationToken);

        await comb();

        Assert.True(tokenPassed);
    }

    [Fact]
    public void GivenMultipleCombineDeferCallsWhenExecutedReturnExpectedResult()
    {
        var expected = 17; // (2 * 2) + 3 + 10 = 4 + 3 + 10 = 17
        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;
        Maybe<int> @object3 = 10;

        var defer1 = @object1.MapDefer(x => x * 2);
        var comb1 = defer1.CombineDefer(@object2, (a, b) => a + b);
        var defer2 = comb1.MapDefer(x => x + @object3.Value);

        var result = defer2();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenNoneInDeferredCombineWhenExecutedReturnNone()
    {
        var @object1 = Maybe<int>.None;
        Maybe<int> @object2 = 3;

        var defer = @object1.MapDefer(x => x + 1);
        var comb = defer.CombineDefer(@object2, (obj1, obj2) => obj1 + obj2);

        var result = comb();

        Assert.False(result.HasValue);
        Assert.Equal(Maybe<int>.None, result);
    }

    [Fact]
    public async Task GivenTryCombineDeferWithExceptionWhenExecutedReturnDefault()
    {
        var expected = 100;
        Maybe<int> @object1 = 2;
        Maybe<int> @object2 = 3;

        var defer1 = @object1.MapDefer((x, ct) => Task.FromResult(x + 1), TestContext.Current.CancellationToken);
        var comb = defer1.TryCombineDefer(@object2, 
            (obj1, obj2, ct) => throw new InvalidOperationException(), 
            () => Task.FromResult(expected), 
            TestContext.Current.CancellationToken);

        var result = await comb();

        Assert.True(result.HasValue);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void GivenNullSelectorWhenCombineThrowArgumentNullException()
    {
        Maybe<int> source = 1;
        Maybe<int> other = 2;

        Assert.Throws<ArgumentNullException>(() => source.Combine(other, (Func<int, int, int>)null!));
    }

    [Fact]
    public void GivenNullSelectorWhenTryCombineThrowArgumentNullException()
    {
        Maybe<int> source = 1;
        Maybe<int> other = 2;

        Assert.Throws<ArgumentNullException>(() => source.TryCombine(other, (Func<int, int, int>)null!, () => 0));
    }

    [Fact]
    public void GivenNullDefaultValueFactoryWhenTryCombineThrowArgumentNullException()
    {
        Maybe<int> source = 1;
        Maybe<int> other = 2;

        Assert.Throws<ArgumentNullException>(() => source.TryCombine(other, (left, right) => left + right, (Func<int>)null!));
    }

    [Fact]
    public void GivenNullSourceWhenCombineDeferWithDeferredSourceAndValueThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((Deferred<Maybe<int>>)null!).CombineDefer((Maybe<string>)"right", (left, right) => left));
    }

    [Fact]
    public void GivenNullSelectorWhenCombineDeferWithDeferredSourceAndValueThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;

        Assert.Throws<ArgumentNullException>(() => source.CombineDefer((Maybe<string>)"right", (Func<int, string, int>)null!));
    }

    [Fact]
    public void GivenNullSourceWhenCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<string>> other = () => "right";

        Assert.Throws<ArgumentNullException>(() => ((Deferred<Maybe<int>>)null!).CombineDefer(other, (left, right) => left));
    }

    [Fact]
    public void GivenNullOtherWhenCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;

        Assert.Throws<ArgumentNullException>(() => source.CombineDefer((Deferred<Maybe<string>>)null!, (left, right) => left));
    }

    [Fact]
    public void GivenNullSelectorWhenCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;
        Deferred<Maybe<string>> other = () => "right";

        Assert.Throws<ArgumentNullException>(() => source.CombineDefer(other, (Func<int, string, int>)null!));
    }

    [Fact]
    public void GivenNullSourceWhenCombineDeferWithDeferredTaskSourceAndValueThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((DeferredTask<Maybe<int>>)null!).CombineDefer(
            (Maybe<string>)"right",
            (left, right, cancellation) => Task.FromResult(left),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSelectorWhenCombineDeferWithDeferredTaskSourceAndValueThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);

        Assert.Throws<ArgumentNullException>(() => source.CombineDefer(
            (Maybe<string>)"right",
            (Func<int, string, CancellationToken, Task<int>>)null!,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSourceWhenCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<string>> other = () => Task.FromResult<Maybe<string>>("right");

        Assert.Throws<ArgumentNullException>(() => ((DeferredTask<Maybe<int>>)null!).CombineDefer(
            other,
            (left, right, cancellation) => Task.FromResult(left),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullOtherWhenCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);

        Assert.Throws<ArgumentNullException>(() => source.CombineDefer(
            (DeferredTask<Maybe<string>>)null!,
            (left, right, cancellation) => Task.FromResult(left),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSelectorWhenCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);
        DeferredTask<Maybe<string>> other = () => Task.FromResult<Maybe<string>>("right");

        Assert.Throws<ArgumentNullException>(() => source.CombineDefer(
            other,
            (Func<int, string, CancellationToken, Task<int>>)null!,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSourceWhenTryCombineDeferWithDeferredSourceAndValueThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((Deferred<Maybe<int>>)null!).TryCombineDefer(
            (Maybe<string>)"right", (left, right) => left, () => 0));
    }

    [Fact]
    public void GivenNullSelectorWhenTryCombineDeferWithDeferredSourceAndValueThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            (Maybe<string>)"right", (Func<int, string, int>)null!, () => 0));
    }

    [Fact]
    public void GivenNullDefaultValueFactoryWhenTryCombineDeferWithDeferredSourceAndValueThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            (Maybe<string>)"right", (left, right) => left, (Func<int>)null!));
    }

    [Fact]
    public void GivenNullSourceWhenTryCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<string>> other = () => "right";

        Assert.Throws<ArgumentNullException>(() => ((Deferred<Maybe<int>>)null!).TryCombineDefer(
            other, (left, right) => left, () => 0));
    }

    [Fact]
    public void GivenNullOtherWhenTryCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            (Deferred<Maybe<string>>)null!, (left, right) => left, () => 0));
    }

    [Fact]
    public void GivenNullSelectorWhenTryCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;
        Deferred<Maybe<string>> other = () => "right";

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            other, (Func<int, string, int>)null!, () => 0));
    }

    [Fact]
    public void GivenNullDefaultValueFactoryWhenTryCombineDeferWithDeferredSourcesThrowArgumentNullException()
    {
        Deferred<Maybe<int>> source = () => 1;
        Deferred<Maybe<string>> other = () => "right";

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            other, (left, right) => left, (Func<int>)null!));
    }

    [Fact]
    public void GivenNullSourceWhenTryCombineDeferWithDeferredTaskSourceAndValueThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => ((DeferredTask<Maybe<int>>)null!).TryCombineDefer(
            (Maybe<string>)"right",
            (left, right, cancellation) => Task.FromResult(left),
            () => Task.FromResult(0),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSelectorWhenTryCombineDeferWithDeferredTaskSourceAndValueThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            (Maybe<string>)"right",
            (Func<int, string, CancellationToken, Task<int>>)null!,
            () => Task.FromResult(0),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullDefaultValueFactoryWhenTryCombineDeferWithDeferredTaskSourceAndValueThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            (Maybe<string>)"right",
            (left, right, cancellation) => Task.FromResult(left),
            (Func<Task<int>>)null!,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSourceWhenTryCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<string>> other = () => Task.FromResult<Maybe<string>>("right");

        Assert.Throws<ArgumentNullException>(() => ((DeferredTask<Maybe<int>>)null!).TryCombineDefer(
            other,
            (left, right, cancellation) => Task.FromResult(left),
            () => Task.FromResult(0),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullOtherWhenTryCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            (DeferredTask<Maybe<string>>)null!,
            (left, right, cancellation) => Task.FromResult(left),
            () => Task.FromResult(0),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullSelectorWhenTryCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);
        DeferredTask<Maybe<string>> other = () => Task.FromResult<Maybe<string>>("right");

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            other,
            (Func<int, string, CancellationToken, Task<int>>)null!,
            () => Task.FromResult(0),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenNullDefaultValueFactoryWhenTryCombineDeferWithDeferredTaskSourcesThrowArgumentNullException()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult<Maybe<int>>(1);
        DeferredTask<Maybe<string>> other = () => Task.FromResult<Maybe<string>>("right");

        Assert.Throws<ArgumentNullException>(() => source.TryCombineDefer(
            other,
            (left, right, cancellation) => Task.FromResult(left),
            (Func<Task<int>>)null!,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenValueWhenTryCombineReturnComposedValue()
    {
        Maybe<int> source = 2;
        Maybe<int> other = 3;

        var result = source.TryCombine(other, (left, right) => left + right, () => -1);

        Assert.True(result.HasValue);
        Assert.Equal(5, result.Value);
    }

    [Fact]
    public void GivenNoneWhenTryCombineReturnNoneAndDoNotInvokeDefaultValueFactory()
    {
        var source = Maybe<int>.None;
        Maybe<int> other = 3;
        var defaultValueFactoryInvoked = false;

        var result = source.TryCombine(other, (left, right) => left + right, () =>
        {
            defaultValueFactoryInvoked = true;
            return -1;
        });

        Assert.False(result.HasValue);
        Assert.Equal(Maybe<int>.None, result);
        Assert.False(defaultValueFactoryInvoked);
    }

    [Fact]
    public void GivenNoneWhenTryCombineDeferReturnNoneAndDoNotInvokeDefaultValueFactory()
    {
        Deferred<Maybe<int>> source = () => Maybe<int>.None;
        Maybe<int> other = 3;
        var defaultValueFactoryInvoked = false;

        var result = source.TryCombineDefer(other, (left, right) => left + right, () =>
        {
            defaultValueFactoryInvoked = true;
            return -1;
        })();

        Assert.False(result.HasValue);
        Assert.Equal(Maybe<int>.None, result);
        Assert.False(defaultValueFactoryInvoked);
    }

    [Fact]
    public async Task GivenNoneWhenTryCombineDeferAsyncReturnNoneAndDoNotInvokeDefaultValueFactory()
    {
        DeferredTask<Maybe<int>> source = () => Task.FromResult(Maybe<int>.None);
        Maybe<int> other = 3;
        var defaultValueFactoryInvoked = false;

        var result = await source.TryCombineDefer(
            other,
            (left, right, cancellation) => Task.FromResult(left + right),
            () =>
            {
                defaultValueFactoryInvoked = true;
                return Task.FromResult(-1);
            },
            TestContext.Current.CancellationToken)();

        Assert.False(result.HasValue);
        Assert.Equal(Maybe<int>.None, result);
        Assert.False(defaultValueFactoryInvoked);
    }

    [Fact]
    public void GivenNoneLeftOperandWhenCombineDeferDoNotInvokeRightOperand()
    {
        Deferred<Maybe<int>> left = () => Maybe<int>.None;
        var rightInvocations = 0;
        Deferred<Maybe<int>> right = () =>
        {
            rightInvocations++;
            return 2;
        };

        var result = left.CombineDefer(right, (leftValue, rightValue) => leftValue + rightValue)();

        Assert.Equal(0, rightInvocations);
        Assert.Equal(Maybe<int>.None, result);
    }

    [Fact]
    public async Task GivenNoneLeftOperandWhenCombineDeferAsyncDoNotInvokeRightOperand()
    {
        DeferredTask<Maybe<int>> left = () => Task.FromResult(Maybe<int>.None);
        var rightInvocations = 0;
        DeferredTask<Maybe<int>> right = () =>
        {
            rightInvocations++;
            return Task.FromResult<Maybe<int>>(2);
        };

        var result = await left.CombineDefer(
            right,
            (leftValue, rightValue, cancellation) => Task.FromResult(leftValue + rightValue),
            TestContext.Current.CancellationToken)();

        Assert.Equal(0, rightInvocations);
        Assert.Equal(Maybe<int>.None, result);
    }

    [Fact]
    public void GivenLeftAndRightValuesWhenCombineDeferInvokeLeftBeforeRightOperand()
    {
        var invocationOrder = new List<string>();
        Deferred<Maybe<int>> left = () =>
        {
            invocationOrder.Add("left");
            return 1;
        };
        Deferred<Maybe<int>> right = () =>
        {
            invocationOrder.Add("right");
            return 2;
        };

        var result = left.CombineDefer(right, (leftValue, rightValue) => leftValue + rightValue)();

        Assert.Equal(new[] { "left", "right" }, invocationOrder);
        Assert.Equal(3, result.Value);
    }

    public struct DummyStruct : IEquatable<DummyStruct>
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public bool Equals(DummyStruct other)
        {
            return Id == other.Id && Name == other.Name;
        }

        public override bool Equals(object? obj)
        {
            return obj is DummyStruct other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name);
        }
    }
}
