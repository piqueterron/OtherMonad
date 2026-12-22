namespace OtherMonad.Either.Tests;

[Trait("Either", "Bind")]
public class EitherBindShould
{
    [Fact]
    public void GivenEitherInRightStateWhenBindReturnsSelectorResult()
    {
        var either = Either<Exception, int>.Create.Right(5);

        var result = either.Bind(x => Either<Exception, string>.Create.Right(x.ToString()));

        Assert.True(result.IsRight);
        Assert.Equal("5", result.Right);
    }

    [Fact]
    public void GivenEitherInLeftStateWhenBindPropagatesLeft()
    {
        var error = new Exception("error");
        var either = Either<Exception, int>.Create.Left(error);

        var result = either.Bind(x => Either<Exception, string>.Create.Right(x.ToString()));

        Assert.True(result.IsLeft);
        Assert.Same(error, result.Left);
    }

    [Fact]
    public void GivenNullSelectorWhenBindThrowsArgumentNullException()
    {
        var either = Either<Exception, int>.Create.Right(1);

        Assert.Throws<ArgumentNullException>(() => either.Bind((Func<int, Either<Exception, string>>)null!));
    }

    [Fact]
    public async Task GivenNullSelectorWhenBindAsyncThrowsArgumentNullException()
    {
        var either = Either<Exception, int>.Create.Right(1);

        await Assert.ThrowsAsync<ArgumentNullException>(() => either.Bind(
            (Func<int, CancellationToken, Task<Either<Exception, string>>>)null!,
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GivenEitherInRightStateWhenBindAsyncReturnsSelectorResult()
    {
        var either = Either<Exception, int>.Create.Right(42);

        var result = await either.Bind(
            (x, ct) => Task.FromResult(Either<Exception, string>.Create.Right(x.ToString())),
            TestContext.Current.CancellationToken);

        Assert.True(result.IsRight);
        Assert.Equal("42", result.Right);
    }

    [Fact]
    public async Task GivenEitherInLeftStateWhenBindAsyncPropagatesLeft()
    {
        var error = new Exception("fail");
        var either = Either<Exception, int>.Create.Left(error);

        var result = await either.Bind(
            (x, ct) => Task.FromResult(Either<Exception, string>.Create.Right(x.ToString())),
            TestContext.Current.CancellationToken);

        Assert.True(result.IsLeft);
        Assert.Same(error, result.Left);
    }

    [Fact]
    public void GivenEitherRightWhenBindToValueTypeReturnCorrectResult()
    {
        var either = Either<string, int>.Create.Right(10);

        var result = either.Bind(x => Either<string, int>.Create.Right(x * 2));

        Assert.True(result.IsRight);
        Assert.Equal(20, result.Right);
    }

    [Fact]
    public void GivenEitherRightWhenBindChangesTypeReturnCorrectType()
    {
        var either = Either<Exception, int>.Create.Right(42);

        var result = either.Bind(x => Either<Exception, bool>.Create.Right(x > 40));

        Assert.True(result.IsRight);
        Assert.True(result.Right);
    }

    [Fact]
    public void GivenEitherRightWhenBindReturnsLeftPropagatesToLeft()
    {
        var either = Either<string, int>.Create.Right(5);
        var errorMsg = "Value too small";

        var result = either.Bind(x => x > 10
            ? Either<string, int>.Create.Right(x)
            : Either<string, int>.Create.Left(errorMsg));

        Assert.True(result.IsLeft);
        Assert.Equal(errorMsg, result.Left);
    }

    [Fact]
    public void GivenChainOfBindsWhenAllRightReturnFinalResult()
    {
        var either = Either<string, int>.Create.Right(2);

        var result = either
            .Bind(x => Either<string, int>.Create.Right(x + 2))
            .Bind(x => Either<string, int>.Create.Right(x * 3))
            .Bind(x => Either<string, int>.Create.Right(x - 2));

        Assert.True(result.IsRight);
        Assert.Equal(10, result.Right);
    }

    [Fact]
    public void GivenChainOfBindsWhenIntermediateLeftStopsPropagation()
    {
        var either = Either<string, int>.Create.Right(2);
        var errorMsg = "Intermediate error";

        var result = either
            .Bind(x => Either<string, int>.Create.Right(x + 2))
            .Bind(x => Either<string, int>.Create.Left(errorMsg))
            .Bind(x => Either<string, int>.Create.Right(x * 10));

        Assert.True(result.IsLeft);
        Assert.Equal(errorMsg, result.Left);
    }

    [Fact]
    public async Task GivenEitherRightWhenBindAsyncWithCancellationTokenUsesToken()
    {
        var cts = new CancellationTokenSource();
        var either = Either<Exception, int>.Create.Right(100);
        var tokenPassed = false;

        var result = await either.Bind((x, ct) =>
        {
            tokenPassed = ct == cts.Token;
            return Task.FromResult(Either<Exception, string>.Create.Right(x.ToString()));
        }, cts.Token);

        Assert.True(tokenPassed);
        Assert.True(result.IsRight);
    }

    [Fact]
    public async Task GivenEitherLeftWhenBindAsyncCancellationTokenNotUsed()
    {
        var cts = new CancellationTokenSource();
        var error = new Exception("error");
        var either = Either<Exception, int>.Create.Left(error);
        var selectorCalled = false;

        var result = await either.Bind((x, ct) =>
        {
            selectorCalled = true;
            return Task.FromResult(Either<Exception, string>.Create.Right(x.ToString()));
        }, cts.Token);

        Assert.False(selectorCalled);
        Assert.True(result.IsLeft);
        Assert.Same(error, result.Left);
    }

    [Fact]
    public void GivenEitherWithStructWhenBindReturnCorrectStruct()
    {
        var either = Either<string, DummyStruct>.Create.Right(new DummyStruct { Id = 1, Name = "Test" });

        var result = either.Bind(x => Either<string, DummyStruct>.Create.Right(
            new DummyStruct { Id = x.Id * 2, Name = x.Name + "_Modified" }));

        Assert.True(result.IsRight);
        Assert.Equal(2, result.Right.Id);
        Assert.Equal("Test_Modified", result.Right.Name);
    }

    [Fact]
    public void GivenEitherRightWhenMapThenBindReturnCorrectResult()
    {
        var either = Either<string, int>.Create.Right(3);

        var result = either
            .Map(x => x * 3)
            .Bind(x => Either<string, string>.Create.Right($"Value: {x}"));

        Assert.True(result.IsRight);
        Assert.Equal("Value: 9", result.Right);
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
