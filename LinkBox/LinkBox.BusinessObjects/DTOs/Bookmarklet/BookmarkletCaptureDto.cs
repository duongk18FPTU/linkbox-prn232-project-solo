using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.DTOs.Bookmarklet;

public class BookmarkletCaptureDto
{
    public string Url { get; set; } = string.Empty;
    public Platform Platform { get; set; }
    public string PlatformName { get; set; } = string.Empty;
    public bool IsAlreadySaved { get; set; }
}
