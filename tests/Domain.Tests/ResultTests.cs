using Listably.Domain.Common;

namespace Listably.Domain.Tests;

public class ResultTests
{
    [Fact]
    public void Success_ReturnsIsSuccessTrue()
    {
        var result = Result.Success();
        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
    }

    [Fact]
    public void SuccessWithValue_ReturnsValue()
    {
        var result = Result.Success(42);
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Failure_ReturnsIsFailureTrue()
    {
        var result = Result.Failure("error occurred");
        Assert.True(result.IsFailure);
        Assert.Equal("error occurred", result.Error);
    }

    [Fact]
    public void FailureGeneric_ReturnsNullValue()
    {
        var result = Result.Failure<string>("not found");
        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.Equal("not found", result.Error);
    }
}
