using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace LinkBox.Tests;

public class DiscoverControllerTests
{
    [Fact]
    public void DiscoverController_RequiresAuthorization()
    {
        var attribute = typeof(DiscoverController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .SingleOrDefault();

        Assert.NotNull(attribute);
    }

    [Fact]
    public async Task GetPublicLinks_UsesUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<IDiscoverService>();
        var filter = new DiscoverFilterDto();
        service.GetPublicLinksAsync(
                filter,
                42,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<DiscoverLinkDto>(
                new List<DiscoverLinkDto>(),
                0,
                1,
                12));
        var controller = CreateController(service, userId: 42);

        await controller.GetPublicLinks(filter, CancellationToken.None);

        await service.Received(1).GetPublicLinksAsync(
            filter,
            42,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LikeAndClone_UseUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<IDiscoverService>();
        service.LikeAsync(73, 42, Arg.Any<CancellationToken>())
            .Returns(new LikeStatusDto
            {
                LinkId = 73,
                LikeCount = 1,
                IsLikedByCurrentUser = true
            });
        service.CloneAsync(73, 42, Arg.Any<CancellationToken>())
            .Returns(new LinkDetailDto
            {
                Id = 90,
                Title = "Private copy",
                Visibility = Visibility.Private
            });
        var controller = CreateController(service, userId: 42);

        await controller.Like(73, CancellationToken.None);
        var cloneResult = await controller.Clone(73, CancellationToken.None);

        await service.Received(1).LikeAsync(
            73,
            42,
            Arg.Any<CancellationToken>());
        await service.Received(1).CloneAsync(
            73,
            42,
            Arg.Any<CancellationToken>());
        var objectResult = Assert.IsType<ObjectResult>(cloneResult);
        Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
    }

    private static DiscoverController CreateController(
        IDiscoverService service,
        int userId)
    {
        return new DiscoverController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) },
                        "TestAuth"))
                }
            }
        };
    }
}
