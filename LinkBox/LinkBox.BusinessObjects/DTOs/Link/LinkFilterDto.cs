using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Link;

public class LinkFilterDto : PaginationFilter
{
    public LinkFilterDto()
    {
        PageSize = 12;
        SortBy = "createdAt";
        IsDescending = true;
    }

    [Range(1, int.MaxValue, ErrorMessage = "Category is invalid.")]
    public int? CategoryId { get; set; }

    [MaxLength(100, ErrorMessage = "Tag must not exceed 100 characters.")]
    public string? Tag { get; set; }

    [EnumDataType(typeof(Platform), ErrorMessage = "Platform is invalid.")]
    public Platform? Platform { get; set; }

    [EnumDataType(typeof(Visibility), ErrorMessage = "Visibility is invalid.")]
    public Visibility? Visibility { get; set; }
}
