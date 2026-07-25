using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Dashboard;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace LinkBox.Tests;

public class DashboardControllerTests
{
    [Fact]
    public void DashboardController_RequiresAuthorization()
    {
        var attribute = typeof(DashboardController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .SingleOrDefault();

        Assert.NotNull(attribute);
    }

    [Fact]
    public void PublicStats_AllowsAnonymousAccess()
    {
        var method = typeof(DashboardController)
            .GetMethod(nameof(DashboardController.GetPublicStats));

        Assert.NotNull(method);
        Assert.NotNull(method!.GetCustomAttributes(
            typeof(AllowAnonymousAttribute),
            inherit: true).SingleOrDefault());
    }

    [Fact]
    public async Task GetUserStats_UsesAuthenticatedClaimAndAcceptsNoUserIdInput()
    {
        var service = Substitute.For<IDashboardService>();
        service.GetUserStatsAsync(42, Arg.Any<CancellationToken>())
            .Returns(new DashboardStatsDto { TotalLinks = 3 });
        var controller = CreateController(service, userId: 42);

        var result = await controller.GetUserStats(CancellationToken.None);

        await service.Received(1).GetUserStatsAsync(
            42,
            Arg.Any<CancellationToken>());
        Assert.IsType<OkObjectResult>(result);
        Assert.Single(typeof(DashboardController)
            .GetMethod(nameof(DashboardController.GetUserStats))!
            .GetParameters());
    }

    [Fact]
    public async Task GetPublicStats_DoesNotRequireAnAuthenticatedPrincipal()
    {
        var service = Substitute.For<IDashboardService>();
        service.GetPublicStatsAsync(Arg.Any<CancellationToken>())
            .Returns(new PublicDashboardStatsDto { TotalPublicLinks = 8 });
        var controller = new DashboardController(service);

        var result = await controller.GetPublicStats(CancellationToken.None);

        await service.Received(1)
            .GetPublicStatsAsync(Arg.Any<CancellationToken>());
        Assert.IsType<OkObjectResult>(result);
    }

    private static DashboardController CreateController(
        IDashboardService service,
        int userId)
    {
        return new DashboardController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[]
                        {
                            new Claim(
                                ClaimTypes.NameIdentifier,
                                userId.ToString())
                        },
                        "TestAuth"))
                }
            }
        };
    }
}
