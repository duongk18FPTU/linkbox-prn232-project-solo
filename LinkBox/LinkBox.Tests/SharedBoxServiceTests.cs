using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class SharedBoxServiceTests
{
    private readonly ISharedBoxRepository _sharedBoxRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILinkRepository _linkRepository;
    private readonly SharedBoxService _service;

    public SharedBoxServiceTests()
    {
        _sharedBoxRepository = Substitute.For<ISharedBoxRepository>();
        _userRepository = Substitute.For<IUserRepository>();
        _linkRepository = Substitute.For<ILinkRepository>();
        _service = new SharedBoxService(
            _sharedBoxRepository,
            _userRepository,
            _linkRepository);
    }

    [Fact]
    public async Task GetUserSharedBoxes_MapsOnlyRepositoryScopedResults()
    {
        var filter = new SharedBoxFilterDto { Scope = "owned" };
        var box = OwnerBox();
        box.Members.Add(Member(box.Id, 2, "minh.tran"));
        box.SharedBoxLinks.Add(SharedLink(box.Id, 21, 1, "Owner link"));
        _sharedBoxRepository.GetAccessiblePageAsync(
                1,
                filter,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<SharedBox>(
                new List<SharedBox> { box },
                1,
                1,
                12));

        var result = await _service.GetUserSharedBoxesAsync(1, filter);

        var item = Assert.Single(result.Items);
        Assert.True(item.IsOwner);
        Assert.Equal(2, item.CollaboratorCount);
        Assert.Equal(1, item.LinkCount);
        await _sharedBoxRepository.Received(1).GetAccessiblePageAsync(
            1,
            filter,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetSharedBox_NonMember_ThrowsNotFoundWithoutLoadingDetails()
    {
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                8,
                77,
                Arg.Any<CancellationToken>())
            .Returns((SharedBox?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.GetSharedBoxByIdAsync(8, 77));
    }

    [Fact]
    public async Task CreateSharedBox_TrimsInputAndUsesAuthenticatedOwner()
    {
        SharedBox? captured = null;
        var details = OwnerBox();
        _sharedBoxRepository.CreateAsync(
                Arg.Do<SharedBox>(box =>
                {
                    captured = box;
                    box.Id = details.Id;
                }),
                Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<SharedBox>());
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                details.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(details);

        var result = await _service.CreateSharedBoxAsync(
            new SharedBoxCreateDto
            {
                Name = "  .NET exam resources  ",
                Description = "  Team notes  "
            },
            ownerId: 1);

        Assert.NotNull(captured);
        Assert.Equal(1, captured!.OwnerId);
        Assert.Equal(".NET exam resources", captured.Name);
        Assert.Equal("Team notes", captured.Description);
        Assert.True(result.IsOwner);
    }

    [Fact]
    public async Task UpdateSharedBox_NonOwner_ThrowsNotFound()
    {
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                8,
                2,
                Arg.Any<CancellationToken>())
            .Returns((SharedBox?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.UpdateSharedBoxAsync(
                8,
                new SharedBoxUpdateDto { Name = "Changed" },
                ownerId: 2));

        await _sharedBoxRepository.DidNotReceive().UpdateAsync(
            Arg.Any<SharedBox>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteSharedBox_OwnerDeletesOnlyBoxAggregate()
    {
        var box = OwnerBox();
        box.SharedBoxLinks.Add(SharedLink(box.Id, 21, 2, "Member link"));
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                box.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(box);

        await _service.DeleteSharedBoxAsync(box.Id, ownerId: 1);

        await _sharedBoxRepository.Received(1).DeleteAsync(
            box,
            Arg.Any<CancellationToken>());
        await _linkRepository.DidNotReceive().DeleteAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task InviteMember_SelfInvite_ThrowsBadRequest()
    {
        var box = OwnerBox();
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                box.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(box);
        _userRepository.GetByEmailAsync("owner@linkbox.test").Returns(box.Owner);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.InviteMemberAsync(
                box.Id,
                new SharedBoxInviteDto { Email = " OWNER@linkbox.test " },
                ownerId: 1));

        await _sharedBoxRepository.DidNotReceive().AddMemberIfMissingAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task InviteMember_ExistingMember_ThrowsBadRequest()
    {
        var box = OwnerBox();
        var member = Member(box.Id, 2, "minh.tran");
        box.Members.Add(member);
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                box.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(box);
        _userRepository.GetByEmailAsync(member.User.Email).Returns(member.User);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.InviteMemberAsync(
                box.Id,
                new SharedBoxInviteDto { Email = member.User.Email },
                ownerId: 1));
    }

    [Fact]
    public async Task InviteMember_ConcurrentDuplicateInsert_IsBlocked()
    {
        var box = OwnerBox();
        var invited = User(2, "minh.tran");
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                box.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(box);
        _userRepository.GetByEmailAsync(invited.Email).Returns(invited);
        _sharedBoxRepository.AddMemberIfMissingAsync(
                box.Id,
                invited.Id,
                Arg.Any<CancellationToken>())
            .Returns(false);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.InviteMemberAsync(
                box.Id,
                new SharedBoxInviteDto { Email = invited.Email },
                ownerId: 1));
    }

    [Fact]
    public async Task InviteMember_RegisteredUser_ReturnsNewMember()
    {
        var before = OwnerBox();
        var invited = User(2, "minh.tran");
        var after = OwnerBox();
        after.Members.Add(Member(after.Id, invited.Id, invited.Username));
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                before.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(before, after);
        _userRepository.GetByEmailAsync(invited.Email).Returns(invited);
        _sharedBoxRepository.AddMemberIfMissingAsync(
                before.Id,
                invited.Id,
                Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _service.InviteMemberAsync(
            before.Id,
            new SharedBoxInviteDto { Email = invited.Email },
            ownerId: 1);

        Assert.Equal(invited.Id, result.UserId);
        Assert.Equal(invited.Email, result.Email);
    }

    [Fact]
    public async Task AddLink_MemberCanAddOnlyOwnedPersonalLink()
    {
        var before = MemberBox(currentUserId: 2);
        var personalLink = new Link
        {
            Id = 21,
            UserId = 2,
            Url = "https://learn.microsoft.com/aspnet/core",
            Title = "ASP.NET Core documentation",
            Platform = Platform.Other
        };
        var after = MemberBox(currentUserId: 2);
        after.SharedBoxLinks.Add(new SharedBoxLink
        {
            SharedBoxId = after.Id,
            LinkId = personalLink.Id,
            Link = personalLink,
            AddedByUserId = 2,
            AddedByUser = User(2, "minh.tran"),
            AddedAt = DateTime.UtcNow
        });
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                before.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(before, after);
        _linkRepository.GetOwnedByIdWithDetailsAsync(
                personalLink.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(personalLink);
        _sharedBoxRepository.AddLinkIfMissingAsync(
                before.Id,
                personalLink.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _service.AddLinkAsync(
            before.Id,
            new SharedBoxAddLinkDto { LinkId = personalLink.Id },
            userId: 2);

        Assert.Equal(personalLink.Id, result.LinkId);
        Assert.True(result.CanRemove);
    }

    [Fact]
    public async Task AddLink_OtherUsersLink_ThrowsNotFound()
    {
        var box = MemberBox(currentUserId: 2);
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                box.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(box);
        _linkRepository.GetOwnedByIdWithDetailsAsync(
                91,
                2,
                Arg.Any<CancellationToken>())
            .Returns((Link?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.AddLinkAsync(
                box.Id,
                new SharedBoxAddLinkDto { LinkId = 91 },
                userId: 2));

        await _sharedBoxRepository.DidNotReceive().AddLinkIfMissingAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveLink_OwnerCanRemoveAnyContribution()
    {
        var box = OwnerBox();
        box.SharedBoxLinks.Add(SharedLink(box.Id, 21, 2, "Member link"));
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                box.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(box);
        _sharedBoxRepository.RemoveLinkAsync(
                box.Id,
                21,
                Arg.Any<CancellationToken>())
            .Returns(true);

        await _service.RemoveLinkAsync(box.Id, 21, userId: 1);

        await _sharedBoxRepository.Received(1).RemoveLinkAsync(
            box.Id,
            21,
            Arg.Any<CancellationToken>());
        await _linkRepository.DidNotReceive().DeleteAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task RemoveLink_MemberCannotRemoveAnotherMembersContribution()
    {
        var box = MemberBox(currentUserId: 2);
        box.SharedBoxLinks.Add(SharedLink(box.Id, 21, 3, "Another member link"));
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                box.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(box);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.RemoveLinkAsync(box.Id, 21, userId: 2));

        await _sharedBoxRepository.DidNotReceive().RemoveLinkAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveLink_NonMember_ThrowsNotFound()
    {
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                8,
                77,
                Arg.Any<CancellationToken>())
            .Returns((SharedBox?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.RemoveLinkAsync(8, 21, userId: 77));
    }

    [Fact]
    public async Task LeaveSharedBox_OwnerCannotLeaveWithoutOwnershipTransfer()
    {
        var box = OwnerBox();
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                box.Id,
                1,
                Arg.Any<CancellationToken>())
            .Returns(box);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.LeaveSharedBoxAsync(box.Id, userId: 1));

        await _sharedBoxRepository.DidNotReceive().RemoveMemberAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LeaveSharedBox_MemberRemovesOnlyMembership()
    {
        var box = MemberBox(currentUserId: 2);
        _sharedBoxRepository.GetAccessibleByIdWithDetailsAsync(
                box.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(box);
        _sharedBoxRepository.RemoveMemberAsync(
                box.Id,
                2,
                Arg.Any<CancellationToken>())
            .Returns(true);

        await _service.LeaveSharedBoxAsync(box.Id, userId: 2);

        await _sharedBoxRepository.Received(1).RemoveMemberAsync(
            box.Id,
            2,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveMember_NonOwnerCannotResolveOwnedBox()
    {
        _sharedBoxRepository.GetOwnedByIdWithDetailsAsync(
                8,
                2,
                Arg.Any<CancellationToken>())
            .Returns((SharedBox?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.RemoveMemberAsync(8, memberUserId: 3, ownerId: 2));
    }

    private static SharedBox OwnerBox()
    {
        return new SharedBox
        {
            Id = 8,
            Name = ".NET exam resources",
            Description = "A collaborative study collection.",
            OwnerId = 1,
            Owner = User(1, "lan.nguyen"),
            CreatedAt = new DateTime(2026, 7, 26, 0, 0, 0, DateTimeKind.Utc)
        };
    }

    private static SharedBox MemberBox(int currentUserId)
    {
        var box = OwnerBox();
        box.Members.Add(Member(box.Id, currentUserId, "minh.tran"));
        return box;
    }

    private static SharedBoxMember Member(
        int sharedBoxId,
        int userId,
        string username)
    {
        return new SharedBoxMember
        {
            SharedBoxId = sharedBoxId,
            UserId = userId,
            User = User(userId, username),
            JoinedAt = new DateTime(2026, 7, 26, 1, 0, 0, DateTimeKind.Utc)
        };
    }

    private static SharedBoxLink SharedLink(
        int sharedBoxId,
        int linkId,
        int addedByUserId,
        string title)
    {
        return new SharedBoxLink
        {
            SharedBoxId = sharedBoxId,
            LinkId = linkId,
            Link = new Link
            {
                Id = linkId,
                UserId = addedByUserId,
                Url = $"https://example.com/{linkId}",
                Title = title
            },
            AddedByUserId = addedByUserId,
            AddedByUser = User(addedByUserId, $"user{addedByUserId}"),
            AddedAt = DateTime.UtcNow
        };
    }

    private static User User(int id, string username)
    {
        return new User
        {
            Id = id,
            Username = username,
            Email = $"{username}@linkbox.test",
            PasswordHash = "hashed"
        };
    }
}
