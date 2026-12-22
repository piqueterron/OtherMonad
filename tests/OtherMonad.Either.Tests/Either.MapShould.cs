namespace OtherMonad.Either.Tests;

[Trait("Either", "Map")]
public class EitherMapShould
{
    [Fact]
    public void GivenEitherInRightStateWhenMapReturnsTransformedRight()
    {
        var either = Either<Exception, int>.Create.Right(10);

        var result = either.Map(x => x * 2);

        Assert.True(result.IsRight);
        Assert.Equal(20, result.Right);
    }

    [Fact]
    public void GivenEitherInLeftStateWhenMapPropagatesLeft()
    {
        var error = new Exception("error");
        var either = Either<Exception, int>.Create.Left(error);

        var result = either.Map(x => x * 2);

        Assert.True(result.IsLeft);
        Assert.Same(error, result.Left);
    }

    [Fact]
    public void GivenNullSelectorWhenMapThrowsArgumentNullException()
    {
        var either = Either<Exception, int>.Create.Right(1);

        Assert.Throws<ArgumentNullException>(() => either.Map((Func<int, string>)null!));
    }

    [Fact]
    public async Task GivenNullSelectorWhenMapAsyncThrowsArgumentNullException()
    {
        var either = Either<Exception, int>.Create.Right(1);

        await Assert.ThrowsAsync<ArgumentNullException>(() => either.Map(
            (Func<int, CancellationToken, Task<string>>)null!,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GivenEitherInRightStateWhenMapAsyncReturnsTransformedRight()
    {
        var either = Either<Exception, int>.Create.Right(7);

        var result = await either.Map(
            (x, ct) => Task.FromResult(x.ToString()),
            TestContext.Current.CancellationToken);

        Assert.True(result.IsRight);
        Assert.Equal("7", result.Right);
    }

    [Fact]
    public async Task GivenEitherInLeftStateWhenMapAsyncPropagatesLeft()
    {
        var error = new Exception("fail");
        var either = Either<Exception, int>.Create.Left(error);

        var result = await either.Map(
            (x, ct) => Task.FromResult(x.ToString()),
            TestContext.Current.CancellationToken);

        Assert.True(result.IsLeft);
        Assert.Same(error, result.Left);
    }

    [Fact]
    public void GivenEitherRightWhenMapWithComplexTransformReturnCorrectResult()
    {
        var either = Either<string, int>.Create.Right(5);

        var result = either.Map(x => $"Result: {x * x}");

        Assert.True(result.IsRight);
        Assert.Equal("Result: 25", result.Right);
    }

    [Fact]
    public void GivenEitherRightWhenMapToStructReturnCorrectStruct()
    {
        var either = Either<Exception, int>.Create.Right(42);

        var result = either.Map(x => new DummyStruct { Id = x, Name = $"Item{x}" });

        Assert.True(result.IsRight);
        Assert.Equal(42, result.Right.Id);
        Assert.Equal("Item42", result.Right.Name);
    }

    [Fact]
    public void GivenEitherRightWithZeroWhenMapReturnCorrectResult()
    {
        var either = Either<string, int>.Create.Right(0);

        var result = either.Map(x => x + 100);

        Assert.True(result.IsRight);
        Assert.Equal(100, result.Right);
    }

    [Fact]
    public void GivenEitherRightWithBoolWhenMapReturnNegated()
    {
        var either = Either<string, bool>.Create.Right(true);

        var result = either.Map(x => !x);

        Assert.True(result.IsRight);
        Assert.False(result.Right);
    }

    [Fact]
    public void GivenChainOfMapsWhenAllSucceedReturnFinalResult()
    {
        var either = Either<string, int>.Create.Right(10);

        var result = either
            .Map(x => x * 2)
            .Map(x => x + 5)
            .Map(x => $"Final: {x}");

        Assert.True(result.IsRight);
        Assert.Equal("Final: 25", result.Right);
    }

    [Fact]
    public async Task GivenEitherRightWhenMapAsyncWithDelayReturnCorrectResult()
    {
        var either = Either<string, int>.Create.Right(7);

        var result = await either.Map(async (x, ct) =>
        {
            await Task.Delay(1, ct);
            return x * 10;
        }, TestContext.Current.CancellationToken);

        Assert.True(result.IsRight);
        Assert.Equal(70, result.Right);
    }

    [Fact]
    public async Task GivenEitherRightWhenMapAsyncWithCancellationTokenUsesToken()
    {
        var cts = new CancellationTokenSource();
        var either = Either<Exception, int>.Create.Right(50);
        var tokenPassed = false;

        var result = await either.Map((x, ct) =>
        {
            tokenPassed = ct == cts.Token;
            return Task.FromResult(x.ToString());
        }, cts.Token);

        Assert.True(tokenPassed);
        Assert.True(result.IsRight);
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
