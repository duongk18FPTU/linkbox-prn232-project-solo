namespace LinkBox.BusinessObjects.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalLinks { get; set; }
    public int TotalCategories { get; set; }
    public int TotalLikes { get; set; }
    public Dictionary<string, int> LinksByPlatform { get; set; } = new();
    public Dictionary<string, int> LinksByDayOfWeek { get; set; } = new();
    public List<TopCategoryDto> TopCategories { get; set; } = new();
}

public class TopCategoryDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int LinkCount { get; set; }
}
