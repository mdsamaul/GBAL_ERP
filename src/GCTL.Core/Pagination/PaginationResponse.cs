namespace GCTL.Core.Pagination;

public sealed class PaginationResponse<T>
{
    private PaginationResponse(
        IReadOnlyList<T> items,
        int pageNumber,
        int pageSize,
        long totalRecords,
        long totalPages)
    {
        Items = items;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalRecords = totalRecords;
        TotalPages = totalPages;
    }

    public IReadOnlyList<T> Items { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public long TotalRecords { get; }
    public long TotalPages { get; }
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;

    public static PaginationResponse<T> Create(
        PaginationRequest request,
        IEnumerable<T> items,
        long totalRecords)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(items);

        if (totalRecords < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalRecords), "Total records cannot be negative.");
        }

        var pageItems = items.ToArray();
        if (pageItems.Length > request.PageSize)
        {
            throw new ArgumentException("The page cannot contain more items than its page size.", nameof(items));
        }

        var totalPages = totalRecords == 0
            ? 0
            : 1 + ((totalRecords - 1) / request.PageSize);

        return new PaginationResponse<T>(
            Array.AsReadOnly(pageItems),
            request.PageNumber,
            request.PageSize,
            totalRecords,
            totalPages);
    }
}
