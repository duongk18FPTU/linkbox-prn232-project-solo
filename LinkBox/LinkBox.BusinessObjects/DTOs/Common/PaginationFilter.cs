using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.Common;

public class PaginationFilter
{
    private int _pageIndex = 1;
    private int _pageSize = 10;
    private const int MaxPageSize = 100;

    [Range(1, int.MaxValue, ErrorMessage = "PageIndex must be greater than 0")]
    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = value < 1 ? 1 : value;
    }

    [Range(1, MaxPageSize, ErrorMessage = "PageSize must be between 1 and 100")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
    }

    public string? SearchKeyword { get; set; }
    public string? SortBy { get; set; }
    public bool IsDescending { get; set; } = false;
}
