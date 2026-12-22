namespace OtherMonad.Tests;

[Trait("Result", "GetValueOrDefault")]
public class ResultGetValueOrDefaultShould
{
    [Fact]
    public void GivenResultOkWhenGetValueOrDefaultReturnValue()
    {
        var result = Result<int>.Create.Ok(42);

        var output = result.GetValueOrDefault(0);

        Assert.Equal(42, output);
    }

    [Fact]
    public void GivenResultErrWhenGetValueOrDefaultReturnDefault()
    {
        var result = Result<int>.Create.Err(new Exception("error"));

        var output = result.GetValueOrDefault(99);

        Assert.Equal(99, output);
    }

    [Fact]
    public void GivenResultErrWhenGetValueOrDefaultWithNoArgReturnTypeDefault()
    {
        var result = Result<int>.Create.Err(new Exception("error"));

        var output = result.GetValueOrDefault();

        Assert.Equal(0, output);
    }

    [Fact]
    public void GivenResultOkWithStringWhenGetValueOrDefaultReturnValue()
    {
        var result = Result<string>.Create.Ok("hello");

        var output = result.GetValueOrDefault("default");

        Assert.Equal("hello", output);
    }

    [Fact]
    public void GivenResultErrWithStringWhenGetValueOrDefaultReturnDefault()
    {
        var result = Result<string>.Create.Err(new Exception("error"));

        var output = result.GetValueOrDefault("fallback");

        Assert.Equal("fallback", output);
    }
}
