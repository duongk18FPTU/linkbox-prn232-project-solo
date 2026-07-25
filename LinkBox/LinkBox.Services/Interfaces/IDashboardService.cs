using LinkBox.BusinessObjects.DTOs.Dashboard;

namespace LinkBox.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetUserStatsAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<PublicDashboardStatsDto> GetPublicStatsAsync(
        CancellationToken cancellationToken = default);
}
