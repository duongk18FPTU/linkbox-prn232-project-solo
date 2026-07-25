using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Link;

public class LinkVisibilityUpdateDto
{
    [EnumDataType(typeof(Visibility), ErrorMessage = "Visibility is invalid.")]
    public Visibility Visibility { get; set; }
}
