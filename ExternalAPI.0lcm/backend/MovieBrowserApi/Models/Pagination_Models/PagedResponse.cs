namespace MovieBrowserApi.Models.Pagination_Models;

public class PagedResponse<T>
{
    public required List<T> Data { get; set; }
    public required int PageNumber { get; set; }
    public required int PageSize { get; set; }
    public required int TotalRecords { get; set; }
    public required int TotalPages { get; set; }
}