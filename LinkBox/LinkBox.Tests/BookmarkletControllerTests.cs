using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Bookmarklet;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace LinkBox.Tests;

public class BookmarkletControllerTests
{
    [Fact]
    public void BookmarkletController_RequiresAuthorization()
    {
        var attribute = typeof(BookmarkletController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .SingleOrDefault();

        Assert.NotNull(attribute);
    }

    [Fact]
    public async Task PrepareCapture_UsesUserIdFromJwtClaims()
    {
        var service = Substitute.For<IBookmarkletService>();
        var request = new BookmarkletCaptureRequestDto
        {
            Url = "https://www.instagram.com/reel/C9LinkBox/"
        };
        var response = new BookmarkletCaptureDto
        {
            Url = request.Url,
            Platform = Platform.Instagram,
            PlatformName = nameof(Platform.Instagram)
        };

        service.PrepareCaptureAsync(
                request,
                42,
                Arg.Any<CancellationToken>())
            .Returns(response);

        var controller = new BookmarkletController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[]
                        {
                            new Claim(ClaimTypes.NameIdentifier, "42")
                        },
                        "TestAuth"))
                }
            }
        };

        var result = await controller.PrepareCapture(
            request,
            CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        await service.Received(1).PrepareCaptureAsync(
            request,
            42,
            Arg.Any<CancellationToken>());
    }
}
