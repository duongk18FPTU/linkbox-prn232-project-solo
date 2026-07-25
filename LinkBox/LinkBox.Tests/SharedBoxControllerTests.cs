using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace LinkBox.Tests;

public class SharedBoxControllerTests
{
    [Fact]
    public void SharedBoxController_RequiresAuthorization()
    {
        var attribute = typeof(SharedBoxController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .SingleOrDefault();

        Assert.NotNull(attribute);
    }

    [Fact]
    public async Task GetSharedBoxes_UsesUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<ISharedBoxService>();
        var filter = new SharedBoxFilterDto();
        service.GetUserSharedBoxesAsync(
                42,
                filter,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<SharedBoxSummaryDto>(
                new List<SharedBoxSummaryDto>(),
                0,
                1,
                12));
        var controller = CreateController(service, userId: 42);

        await controller.GetSharedBoxes(filter, CancellationToken.None);

        await service.Received(1).GetUserSharedBoxesAsync(
            42,
            filter,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task InviteAddAndRemove_UseUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<ISharedBoxService>();
        service.InviteMemberAsync(
                8,
                Arg.Any<SharedBoxInviteDto>(),
                42,
                Arg.Any<CancellationToken>())
            .Returns(new SharedBoxMemberDto { UserId = 7, Username = "minh.tran" });
        service.AddLinkAsync(
                8,
                Arg.Any<SharedBoxAddLinkDto>(),
                42,
                Arg.Any<CancellationToken>())
            .Returns(new SharedBoxLinkDto { LinkId = 21, Title = "Reference" });
        var controller = CreateController(service, userId: 42);

        await controller.InviteMember(
            8,
            new SharedBoxInviteDto { Email = "minh.tran@linkbox.test" },
            CancellationToken.None);
        await controller.AddLink(
            8,
            new SharedBoxAddLinkDto { LinkId = 21 },
            CancellationToken.None);
        await controller.RemoveLink(8, 21, CancellationToken.None);

        await service.Received(1).InviteMemberAsync(
            8,
            Arg.Any<SharedBoxInviteDto>(),
            42,
            Arg.Any<CancellationToken>());
        await service.Received(1).AddLinkAsync(
            8,
            Arg.Any<SharedBoxAddLinkDto>(),
            42,
            Arg.Any<CancellationToken>());
        await service.Received(1).RemoveLinkAsync(
            8,
            21,
            42,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task OwnerOperations_UseUserIdFromAuthenticatedClaims()
    {
        var service = Substitute.For<ISharedBoxService>();
        service.UpdateSharedBoxAsync(
                8,
                Arg.Any<SharedBoxUpdateDto>(),
                42,
                Arg.Any<CancellationToken>())
            .Returns(new SharedBoxDetailDto { Id = 8, Name = "Updated" });
        var controller = CreateController(service, userId: 42);

        await controller.UpdateSharedBox(
            8,
            new SharedBoxUpdateDto { Name = "Updated" },
            CancellationToken.None);
        await controller.RemoveMember(8, 7, CancellationToken.None);
        await controller.DeleteSharedBox(8, CancellationToken.None);

        await service.Received(1).UpdateSharedBoxAsync(
            8,
            Arg.Any<SharedBoxUpdateDto>(),
            42,
            Arg.Any<CancellationToken>());
        await service.Received(1).RemoveMemberAsync(
            8,
            7,
            42,
            Arg.Any<CancellationToken>());
        await service.Received(1).DeleteSharedBoxAsync(
            8,
            42,
            Arg.Any<CancellationToken>());
    }

    private static SharedBoxController CreateController(
        ISharedBoxService service,
        int userId)
    {
        return new SharedBoxController(service)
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
