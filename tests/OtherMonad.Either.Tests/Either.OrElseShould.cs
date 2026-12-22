namespace OtherMonad.Either.Tests;

[Trait("Either", "OrElse")]
public class EitherOrElseShould
{
    [Fact]
    public void GivenEitherInRightStateWhenOrElseReturnsSelf()
    {
        var either = Either<Exception, string>.Create.Right("ok");
        var fallback = Either<Exception, string>.Create.Right("fallback");

        var result = either.OrElse(fallback);

        Assert.True(result.IsRight);
        Assert.Equal("ok", result.Right);
    }

    [Fact]
    public void GivenEitherInLeftStateWhenOrElseReturnsFallback()
    {
        var either = Either<Exception, string>.Create.Left(new Exception("error"));
        var fallback = Either<Exception, string>.Create.Right("fallback");

        var result = either.OrElse(fallback);

        Assert.True(result.IsRight);
        Assert.Equal("fallback", result.Right);
    }

    [Fact]
    public async Task GivenEitherInRightStateWhenOrElseAsyncReturnsSelf()
    {
        var either = Either<Exception, string>.Create.Right("ok");

        var result = await either.OrElse((ct) => Task.FromResult(Either<Exception, string>.Create.Right("fallback")), TestContext.Current.CancellationToken);

        Assert.True(result.IsRight);
        Assert.Equal("ok", result.Right);
    }

    [Fact]
    public async Task GivenEitherInLeftStateWhenOrElseAsyncReturnsFallback()
    {
        var either = Either<Exception, string>.Create.Left(new Exception("error"));

        var result = await either.OrElse((ct) => Task.FromResult(Either<Exception, string>.Create.Right("fallback")), TestContext.Current.CancellationToken);

        Assert.True(result.IsRight);
        Assert.Equal("fallback", result.Right);
    }

    [Fact]
    public async Task GivenNullFallbackFactoryWhenOrElseAsyncThrowsArgumentNullException()
    {
        var either = Either<Exception, string>.Create.Left(new Exception("error"));

        await Assert.ThrowsAsync<ArgumentNullException>(() => either.OrElse(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void GivenEitherLeftWhenOrElseWithRightFallbackReturnsRightFallback()
    {
        var either = Either<string, int>.Create.Left("error");
        var fallback = Either<string, int>.Create.Right(100);

        var result = either.OrElse(fallback);

        Assert.True(result.IsRight);
        Assert.Equal(100, result.Right);
    }

    [Fact]
    public void GivenEitherLeftWhenOrElseWithLeftFallbackReturnsLeftFallback()
    {
        var either = Either<string, int>.Create.Left("first error");
        var fallback = Either<string, int>.Create.Left("second error");

        var result = either.OrElse(fallback);

        Assert.True(result.IsLeft);
        Assert.Equal("second error", result.Left);
    }

    [Fact]
    public void GivenChainOfOrElseWhenFirstRightReturnFirst()
    {
        var either = Either<string, int>.Create.Right(1);
        var fallback1 = Either<string, int>.Create.Right(2);
        var fallback2 = Either<string, int>.Create.Right(3);

        var result = either.OrElse(fallback1).OrElse(fallback2);

        Assert.True(result.IsRight);
        Assert.Equal(1, result.Right);
    }

    [Fact]
    public void GivenChainOfOrElseWhenAllLeftReturnLastLeft()
    {
        var either = Either<string, int>.Create.Left("err1");
        var fallback1 = Either<string, int>.Create.Left("err2");
        var fallback2 = Either<string, int>.Create.Left("err3");

        var result = either.OrElse(fallback1).OrElse(fallback2);

        Assert.True(result.IsLeft);
        Assert.Equal("err3", result.Left);
    }

    [Fact]
    public async Task GivenEitherLeftWhenOrElseAsyncFactoryReturnsFallback()
    {
        var either = Either<string, int>.Create.Left("error");

        var result = await either.OrElse((ct) => Task.FromResult(Either<string, int>.Create.Right(999)), TestContext.Current.CancellationToken);

        Assert.True(result.IsRight);
        Assert.Equal(999, result.Right);
    }

    [Fact]
    public async Task GivenEitherRightWhenOrElseAsyncFactoryNotCalled()
    {
        var either = Either<string, int>.Create.Right(42);
        var factoryCalled = false;

        var result = await either.OrElse((ct) =>
        {
            factoryCalled = true;
            return Task.FromResult(Either<string, int>.Create.Right(999));
        }, TestContext.Current.CancellationToken);

        Assert.False(factoryCalled);
        Assert.True(result.IsRight);
        Assert.Equal(42, result.Right);
    }

    [Fact]
    public async Task GivenEitherLeftWhenOrElseAsyncWithCancellationTokenUsesToken()
    {
        var cts = new CancellationTokenSource();
        var either = Either<string, int>.Create.Left("error");
        var tokenPassed = false;

        var result = await either.OrElse((ct) =>
        {
            tokenPassed = ct == cts.Token;
            return Task.FromResult(Either<string, int>.Create.Right(100));
        }, cts.Token);

        Assert.True(tokenPassed);
        Assert.True(result.IsRight);
    }

    [Fact]
    public void GivenComplexChainWhenBindMapOrElseReturnCorrectResult()
    {
        var either = Either<string, int>.Create.Right(5);

        var result = either
            .Bind(x => x > 3 ? Either<string, int>.Create.Right(x * 2) : Either<string, int>.Create.Left("too small"))
            .Map(x => x + 10)
            .OrElse(Either<string, int>.Create.Right(0));

        Assert.True(result.IsRight);
        Assert.Equal(20, result.Right);
    }

    [Fact]
    public void GivenComplexChainWhenBindFailsOrElseProvidesFallback()
    {
        var either = Either<string, int>.Create.Right(2);

        var result = either
            .Bind(x => x > 3 ? Either<string, int>.Create.Right(x * 2) : Either<string, int>.Create.Left("too small"))
            .Map(x => x + 10)
            .OrElse(Either<string, int>.Create.Right(999));

        Assert.True(result.IsRight);
        Assert.Equal(999, result.Right);
    }
}
