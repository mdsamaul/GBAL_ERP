namespace GCTL.Core.Pagination;

public sealed record PaginationRequest : PageRequest
{
    public PaginationRequest(
        int pageNumber = 1,
        int pageSize = DefaultPageSize,
        string? searchTerm = null,
        string? sortColumn = null,
        string? sortOrder = "desc")
        : base(pageNumber, pageSize)
    {
        PageNumber = Page;
        SearchTerm = NormalizeOptional(searchTerm);
        SortColumn = NormalizeOptional(sortColumn);
        SortOrder = NormalizeSortOrder(sortOrder);
    }

    public int PageNumber { get; }
    public string? SearchTerm { get; }
    public string? SortColumn { get; }
    public string SortOrder { get; }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeSortOrder(string? sortOrder)
    {
        if (string.IsNullOrWhiteSpace(sortOrder))
        {
            return "desc";
        }

        var normalized = sortOrder.Trim();
        if (!normalized.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
            !normalized.Equals("desc", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Sort order must be 'asc' or 'desc'.", nameof(sortOrder));
        }

        return normalized.ToLowerInvariant();
    }
}
