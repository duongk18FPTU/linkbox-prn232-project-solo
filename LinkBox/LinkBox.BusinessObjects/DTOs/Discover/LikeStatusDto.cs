namespace LinkBox.BusinessObjects.DTOs.Discover;

public class LikeStatusDto
{
    public int LinkId { get; set; }
    public int LikeCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
}
