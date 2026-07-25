using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Embed;

public class LinkEmbedPreviewDto
{
    public int LinkId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Platform Platform { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public bool IsEmbeddable { get; set; }
    public string? EmbedUrl { get; set; }
    public string OriginalUrl { get; set; } = string.Empty;
    public string FallbackMessage { get; set; } = string.Empty;
}
