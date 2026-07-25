using LinkBox.BusinessObjects.DTOs.Dashboard;

namespace LinkBox.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardStatsDto> GetUserStatsAsync(
        int userId,
        DateTime rangeStartUtc,
        DateTime rangeEndUtc,
        CancellationToken cancellationToken = default);

    Task<PublicDashboardStatsDto> GetPublicStatsAsync(
        CancellationToken cancellationToken = default);
}
