using GoodBagsAndAccessories.Core.Errors;
using GoodBagsAndAccessories.Core.Pagination;
using GoodBagsAndAccessories.Core.Results;

namespace GoodBagsAndAccessories.Core.Tests;

public class ResultTests
{
    [Fact]
    public void Success_ContainsValue()
    {
        var result = Result<string>.Success("ready");

        Assert.True(result.IsSuccess);
        Assert.Equal("ready", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_ContainsError()
    {
        var error = new Error("validation.invalid", "The input is invalid.");

        var result = Result<string>.Failure(error);

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
        Assert.Null(result.Value);
    }

    [Fact]
    public void PageRequest_RejectsOutOfRangePageSize()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(pageSize: 101));
    }
}
