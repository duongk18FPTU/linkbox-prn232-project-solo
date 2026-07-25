using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;
    private readonly TimeProvider _timeProvider;

    public DashboardService(
        IDashboardRepository dashboardRepository,
        TimeProvider timeProvider)
    {
        _dashboardRepository = dashboardRepository;
        _timeProvider = timeProvider;
    }

    public async Task<DashboardStatsDto> GetUserStatsAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var generatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        var rangeStartUtc = generatedAtUtc.Date.AddDays(-6);
        var rangeEndUtc = generatedAtUtc.Date.AddDays(1);

        var stats = await _dashboardRepository.GetUserStatsAsync(
            userId,
            rangeStartUtc,
            rangeEndUtc,
            cancellationToken);

        stats.RangeStartUtc = DateTime.SpecifyKind(rangeStartUtc, DateTimeKind.Utc);
        stats.RangeEndUtc = DateTime.SpecifyKind(rangeEndUtc, DateTimeKind.Utc);
        stats.GeneratedAtUtc = DateTime.SpecifyKind(generatedAtUtc, DateTimeKind.Utc);
        return stats;
    }

    public Task<PublicDashboardStatsDto> GetPublicStatsAsync(
        CancellationToken cancellationToken = default)
    {
        return _dashboardRepository.GetPublicStatsAsync(cancellationToken);
    }
}
