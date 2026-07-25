using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Discover;

public class DiscoverLinkDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public Platform Platform { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string OwnerUsername { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public int LikeCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
    public DateTime CreatedAt { get; set; }
}
