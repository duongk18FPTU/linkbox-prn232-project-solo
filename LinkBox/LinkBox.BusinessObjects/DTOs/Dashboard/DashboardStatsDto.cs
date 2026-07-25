namespace LinkBox.BusinessObjects.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalLinks { get; set; }
    public int TotalCategories { get; set; }
    public int TotalSharedBoxes { get; set; }
    public int TotalPublicLinks { get; set; }
    public int TotalLikesReceived { get; set; }
    public DateTime RangeStartUtc { get; set; }
    public DateTime RangeEndUtc { get; set; }
    public DateTime GeneratedAtUtc { get; set; }
    public List<PlatformLinkCountDto> LinksByPlatform { get; set; } = new();
    public List<DailyLinkCountDto> LinksByDay { get; set; } = new();
    public List<TopCategoryDto> TopCategories { get; set; } = new();
}

public class PlatformLinkCountDto
{
    public string Platform { get; set; } = string.Empty;
    public int LinkCount { get; set; }
}

public class DailyLinkCountDto
{
    public DateTime DateUtc { get; set; }
    public int LinkCount { get; set; }
}

public class TopCategoryDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int LinkCount { get; set; }
}

public class PublicDashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalPublicLinks { get; set; }
    public int TotalPublicLikes { get; set; }
    public int TotalActiveTags { get; set; }
    public List<TopContributorDto> TopContributors { get; set; } = new();
    public List<TrendingTagDto> TrendingTags { get; set; } = new();
}

public class TopContributorDto
{
    public string Username { get; set; } = string.Empty;
    public int PublicLinkCount { get; set; }
    public int LikeCount { get; set; }
}

public class TrendingTagDto
{
    public string TagName { get; set; } = string.Empty;
    public int PublicLinkCount { get; set; }
}
