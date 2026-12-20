using GCTL.Core.Errors;
using GCTL.Core.Results;

namespace GCTL.Core.Tests;

public sealed class ResultContractTests
{
    [Fact]
    public void NonGenericSuccess_HasNoError()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
    }

    [Fact]
    public void NonGenericFailure_PreservesCategorizedError()
    {
        var error = new Error("validation.invalid", "The input is invalid.", ErrorCategory.Validation);

        var result = Result.Failure(error);

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void GenericSuccess_ContainsValue()
    {
        var result = Result<string>.Success("ready");

        Assert.True(result.IsSuccess);
        Assert.Equal("ready", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void GenericFailure_ContainsErrorAndNoValue()
    {
        var error = new Error("operation.failed", "The operation failed.");

        var result = Result<string>.Failure(error);

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
        Assert.Null(result.Value);
    }

    [Theory]
    [InlineData("", "message")]
    [InlineData("code", "")]
    public void Error_RequiresCodeAndMessage(string code, string message)
    {
        Assert.Throws<ArgumentException>(() => new Error(code, message));
    }
}
