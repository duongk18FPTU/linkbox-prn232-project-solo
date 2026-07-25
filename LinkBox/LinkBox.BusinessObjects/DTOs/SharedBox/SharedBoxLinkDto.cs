using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxLinkDto
{
    public int LinkId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public Platform Platform { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int AddedByUserId { get; set; }
    public string AddedByUsername { get; set; } = string.Empty;
    public DateTime AddedAt { get; set; }
    public bool CanRemove { get; set; }
}
