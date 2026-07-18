using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Link;

public class LinkResponseDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public Platform Platform { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public Visibility Visibility { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public List<string> Tags { get; set; } = new();
    public int LikeCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
    public DateTime CreatedAt { get; set; }
}
