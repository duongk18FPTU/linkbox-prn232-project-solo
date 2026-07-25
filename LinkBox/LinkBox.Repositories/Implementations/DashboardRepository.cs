using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;

namespace LinkBox.Repositories.Implementations;

public class DashboardRepository : IDashboardRepository
{
    private readonly DashboardDAO _dashboardDAO;

    public DashboardRepository(DashboardDAO dashboardDAO)
    {
        _dashboardDAO = dashboardDAO;
    }

    public Task<DashboardStatsDto> GetUserStatsAsync(
        int userId,
        DateTime rangeStartUtc,
        DateTime rangeEndUtc,
        CancellationToken cancellationToken = default)
    {
        return _dashboardDAO.GetUserStatsAsync(
            userId,
            rangeStartUtc,
            rangeEndUtc,
            cancellationToken);
    }

    public Task<PublicDashboardStatsDto> GetPublicStatsAsync(
        CancellationToken cancellationToken = default)
    {
        return _dashboardDAO.GetPublicStatsAsync(cancellationToken);
    }
}
