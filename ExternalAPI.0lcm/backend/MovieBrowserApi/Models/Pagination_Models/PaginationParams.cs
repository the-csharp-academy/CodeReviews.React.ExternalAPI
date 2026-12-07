namespace MovieBrowserApi.Models.Pagination_Models;

public class PaginationParams
{
    private const int MaxPageSize = 50;

    private int _defaultPageSize = 10;
    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _defaultPageSize;
        set => _defaultPageSize = value > MaxPageSize ? MaxPageSize : value;
    }

    public string? SearchTerm { get; set; }
}