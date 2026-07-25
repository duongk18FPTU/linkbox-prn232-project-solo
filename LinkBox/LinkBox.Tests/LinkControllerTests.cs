using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace LinkBox.Tests;

public class LinkControllerTests
{
    [Fact]
    public void LinkController_RequiresAuthorization()
    {
        var attribute = typeof(LinkController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .SingleOrDefault();

        Assert.NotNull(attribute);
    }

    [Fact]
    public async Task GetLinks_UsesUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<ILinkService>();
        var filter = new LinkFilterDto();
        service.GetUserLinksAsync(
                42,
                filter,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<LinkListItemDto>(
                new List<LinkListItemDto>(),
                0,
                1,
                12));

        var controller = new LinkController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, "42") },
                        "TestAuth"))
                }
            }
        };

        await controller.GetLinks(filter, CancellationToken.None);

        await service.Received(1).GetUserLinksAsync(
            42,
            filter,
            Arg.Any<CancellationToken>());
    }
}
