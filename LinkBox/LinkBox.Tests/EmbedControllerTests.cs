using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Embed;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace LinkBox.Tests;

public class EmbedControllerTests
{
    [Fact]
    public void EmbedController_RequiresAuthorization()
    {
        var attribute = typeof(EmbedController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .SingleOrDefault();

        Assert.NotNull(attribute);
    }

    [Fact]
    public async Task GetPreview_UsesUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<IEmbedService>();
        service.GetPreviewAsync(
                73,
                42,
                Arg.Any<CancellationToken>())
            .Returns(new LinkEmbedPreviewDto
            {
                LinkId = 73,
                Title = "Owned video",
                Platform = Platform.YouTube,
                PlatformName = "YouTube",
                IsEmbeddable = true,
                EmbedUrl = "https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ",
                OriginalUrl = "https://youtu.be/dQw4w9WgXcQ"
            });

        var controller = new EmbedController(service)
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

        await controller.GetPreview(73, CancellationToken.None);

        await service.Received(1).GetPreviewAsync(
            73,
            42,
            Arg.Any<CancellationToken>());
    }
}
