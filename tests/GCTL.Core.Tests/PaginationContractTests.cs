using GCTL.Core.Pagination;

namespace GCTL.Core.Tests;

public sealed class PaginationContractTests
{
    [Fact]
    public void PaginationRequest_ValidatesAndNormalizesRequest()
    {
        var request = new PaginationRequest(
            pageNumber: 3,
            pageSize: 10,
            searchTerm: "  bag  ",
            sortColumn: "  Name  ",
            sortOrder: "ASC");

        Assert.Equal(3, request.PageNumber);
        Assert.Equal(10, request.PageSize);
        Assert.Equal(20, request.Offset);
        Assert.Equal("bag", request.SearchTerm);
        Assert.Equal("Name", request.SortColumn);
        Assert.Equal("asc", request.SortOrder);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void PaginationRequest_RejectsInvalidPageBounds(int pageNumber, int pageSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaginationRequest(pageNumber, pageSize));
    }

    [Fact]
    public void PaginationRequest_RejectsUnsupportedSortOrder()
    {
        Assert.Throws<ArgumentException>(
            () => new PaginationRequest(sortOrder: "sideways"));
    }

    [Theory]
    [InlineData(1, false, true)]
    [InlineData(2, true, true)]
    [InlineData(3, true, false)]
    public void PaginationResponse_CalculatesPageFlags(
        int pageNumber,
        bool hasPreviousPage,
        bool hasNextPage)
    {
        var response = PaginationResponse<string>.Create(
            new PaginationRequest(pageNumber, pageSize: 10),
            ["item"],
            totalRecords: 21);

        Assert.Equal(21, response.TotalRecords);
        Assert.Equal(3, response.TotalPages);
        Assert.Equal(pageNumber, response.PageNumber);
        Assert.Equal(hasPreviousPage, response.HasPreviousPage);
        Assert.Equal(hasNextPage, response.HasNextPage);
    }

    [Fact]
    public void PaginationResponse_EmptySetHasNoPages()
    {
        var response = PaginationResponse<string>.Create(
            new PaginationRequest(),
            Array.Empty<string>(),
            totalRecords: 0);

        Assert.Empty(response.Items);
        Assert.Equal(0, response.TotalPages);
        Assert.False(response.HasPreviousPage);
        Assert.False(response.HasNextPage);
    }

    [Fact]
    public void PaginationResponse_RejectsNegativeTotalsAndOversizedPages()
    {
        var request = new PaginationRequest(pageSize: 1);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => PaginationResponse<string>.Create(request, Array.Empty<string>(), -1));
        Assert.Throws<ArgumentException>(
            () => PaginationResponse<string>.Create(request, ["one", "two"], 2));
    }
}
