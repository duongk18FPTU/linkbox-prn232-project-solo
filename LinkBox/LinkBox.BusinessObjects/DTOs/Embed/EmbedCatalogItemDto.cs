using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Embed;

public class EmbedCatalogItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Platform Platform { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int LikeCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
