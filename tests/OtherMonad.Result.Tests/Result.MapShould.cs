namespace OtherMonad.Tests;

[Trait("Result", "Map")]
public class ResultMapShould
{
    [Fact]
    public void GivenResultOkWhenMapReturnsTransformedValue()
    {
        var result = Result<int>.Create.Ok(10);

        var output = result.Map(x => x * 2);

        Assert.True(output.IsOk);
        Assert.Equal(20, output.Value);
    }

    [Fact]
    public void GivenResultErrWhenMapPropagatesError()
    {
        var error = new Exception("error");
        var result = Result<int>.Create.Err(error);

        var output = result.Map(x => x * 2);

        Assert.True(output.IsErr);
        Assert.Same(error, output.Error);
    }

    [Fact]
    public void GivenNullSelectorWhenMapThrowsArgumentNullException()
    {
        var result = Result<int>.Create.Ok(1);

        Assert.Throws<ArgumentNullException>(() => result.Map((Func<int, string>)null!));
    }

    [Fact]
    public async Task GivenResultOkWhenMapAsyncReturnsTransformedValue()
    {
        var result = Result<int>.Create.Ok(7);

        var output = await result.Map(
            (x, ct) => Task.FromResult(x.ToString()),
            TestContext.Current.CancellationToken);

        Assert.True(output.IsOk);
        Assert.Equal("7", output.Value);
    }

    [Fact]
    public async Task GivenResultErrWhenMapAsyncPropagatesError()
    {
        var error = new Exception("fail");
        var result = Result<int>.Create.Err(error);

        var output = await result.Map(
            (x, ct) => Task.FromResult(x.ToString()),
            TestContext.Current.CancellationToken);

        Assert.True(output.IsErr);
        Assert.Same(error, output.Error);
    }

    [Fact]
    public void GivenChainOfMapsWhenAllOkReturnFinalResult()
    {
        var result = Result<int>.Create.Ok(10);

        var output = result
            .Map(x => x * 2)
            .Map(x => x + 5)
            .Map(x => $"Final: {x}");

        Assert.True(output.IsOk);
        Assert.Equal("Final: 25", output.Value);
    }

    [Fact]
    public async Task GivenResultOkWhenMapAsyncWithCancellationTokenPassesToken()
    {
        var cts = new CancellationTokenSource();
        var result = Result<int>.Create.Ok(50);
        var tokenPassed = false;

        var output = await result.Map((x, ct) =>
        {
            tokenPassed = ct == cts.Token;
            return Task.FromResult(x.ToString());
        }, cts.Token);

        Assert.True(tokenPassed);
        Assert.True(output.IsOk);
    }

    [Fact]
    public async Task GivenNullSelectorWhenMapAsyncThrowsArgumentNullException()
    {
        var result = Result<int>.Create.Ok(1);

        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            result.Map(
                (Func<int, CancellationToken, Task<string>>)null!,
                TestContext.Current.CancellationToken));
    }
}
