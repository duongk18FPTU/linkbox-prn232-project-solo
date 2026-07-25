using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.DTOs.Common;

namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxFilterDto : PaginationFilter
{
    public SharedBoxFilterDto()
    {
        PageSize = 12;
        SortBy = "updatedAt";
        IsDescending = true;
    }

    [RegularExpression(
        "^(all|owned|joined)$",
        ErrorMessage = "Scope must be all, owned, or joined.")]
    public string Scope { get; set; } = "all";
}
