using LinkBox.BusinessObjects.DTOs.Dashboard;

namespace LinkBox.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetUserStatsAsync(int userId);
}
