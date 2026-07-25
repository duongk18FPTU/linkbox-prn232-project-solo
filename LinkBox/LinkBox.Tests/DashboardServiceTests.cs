using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetUserStats_UsesSevenUtcCalendarDaysRegardlessOfCallerOffset()
    {
        var repository = Substitute.For<IDashboardRepository>();
        var instantWithBangkokOffset = new DateTimeOffset(
            2026,
            7,
            27,
            1,
            30,
            0,
            TimeSpan.FromHours(7));
        var service = new DashboardService(
            repository,
            new FixedTimeProvider(instantWithBangkokOffset));
        repository.GetUserStatsAsync(
                42,
                Arg.Any<DateTime>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns(new DashboardStatsDto());

        var result = await service.GetUserStatsAsync(42);

        var expectedStart = new DateTime(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc);
        var expectedEnd = new DateTime(2026, 7, 27, 0, 0, 0, DateTimeKind.Utc);
        await repository.Received(1).GetUserStatsAsync(
            42,
            expectedStart,
            expectedEnd,
            Arg.Any<CancellationToken>());
        Assert.Equal(expectedStart, result.RangeStartUtc);
        Assert.Equal(expectedEnd, result.RangeEndUtc);
        Assert.Equal(
            new DateTime(2026, 7, 26, 18, 30, 0, DateTimeKind.Utc),
            result.GeneratedAtUtc);
    }

    [Fact]
    public async Task GetPublicStats_DelegatesWithoutAUserIdentifier()
    {
        var repository = Substitute.For<IDashboardRepository>();
        var expected = new PublicDashboardStatsDto { TotalUsers = 12 };
        repository.GetPublicStatsAsync(Arg.Any<CancellationToken>())
            .Returns(expected);
        var service = new DashboardService(repository, TimeProvider.System);

        var result = await service.GetPublicStatsAsync();

        Assert.Same(expected, result);
        await repository.Received(1)
            .GetPublicStatsAsync(Arg.Any<CancellationToken>());
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}
