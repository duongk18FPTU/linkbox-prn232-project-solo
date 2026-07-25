using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxAddLinkDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid link.")]
    public int LinkId { get; set; }
}
