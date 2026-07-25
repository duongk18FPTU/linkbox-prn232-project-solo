using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class DiscoverServiceTests
{
    private readonly ILinkRepository _linkRepository;
    private readonly ILikeRepository _likeRepository;
    private readonly DiscoverService _service;

    public DiscoverServiceTests()
    {
        _linkRepository = Substitute.For<ILinkRepository>();
        _likeRepository = Substitute.For<ILikeRepository>();
        _service = new DiscoverService(_linkRepository, _likeRepository);
    }

    [Fact]
    public async Task GetPublicLinks_MapsPublicMetadataAndCurrentUsersLikeState()
    {
        var filter = new DiscoverFilterDto
        {
            SearchKeyword = "security",
            Platform = Platform.GitHub,
            Tag = "dotnet",
            SortBy = "popular"
        };
        var link = PublicLink();
        link.Likes.Add(new Like { Id = 1, LinkId = link.Id, UserId = 42 });
        _linkRepository.GetPublicPageAsync(
                filter,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<Link>(new List<Link> { link }, 1, 1, 12));

        var result = await _service.GetPublicLinksAsync(filter, currentUserId: 42);

        var item = Assert.Single(result.Items);
        Assert.Equal("linh.nguyen", item.OwnerUsername);
        Assert.Equal("dotnet", Assert.Single(item.Tags));
        Assert.True(item.IsLikedByCurrentUser);
        Assert.Equal(1, item.LikeCount);
        await _linkRepository.Received(1).GetPublicPageAsync(
            filter,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetPublicLink_PrivateDeletedOrMissing_ThrowsNotFound()
    {
        _linkRepository.GetPublicByIdWithDetailsAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns((Link?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.GetPublicLinkAsync(15, currentUserId: 42));
    }

    [Fact]
    public async Task Like_PublicLink_UsesIdempotentRepositoryOperation()
    {
        _linkRepository.GetPublicByIdWithDetailsAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns(PublicLink());
        _likeRepository.CountByLinkIdAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns(3);

        var result = await _service.LikeAsync(15, currentUserId: 42);

        Assert.True(result.IsLikedByCurrentUser);
        Assert.Equal(3, result.LikeCount);
        await _likeRepository.Received(1).AddIfMissingAsync(
            42,
            15,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Unlike_PublicLink_UsesIdempotentRepositoryOperation()
    {
        _linkRepository.GetPublicByIdWithDetailsAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns(PublicLink());
        _likeRepository.CountByLinkIdAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns(2);

        var result = await _service.UnlikeAsync(15, currentUserId: 42);

        Assert.False(result.IsLikedByCurrentUser);
        Assert.Equal(2, result.LikeCount);
        await _likeRepository.Received(1).RemoveIfPresentAsync(
            42,
            15,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Like_LinkNoLongerPublic_DoesNotCreateLike()
    {
        _linkRepository.GetPublicByIdWithDetailsAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns((Link?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.LikeAsync(15, currentUserId: 42));

        await _likeRepository.DidNotReceive().AddIfMissingAsync(
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Clone_PublicLink_CreatesIndependentPrivateCopyWithoutCategory()
    {
        Link? captured = null;
        var source = PublicLink();
        source.CategoryId = 8;
        _linkRepository.GetPublicByIdWithDetailsAsync(
                source.Id,
                Arg.Any<CancellationToken>())
            .Returns(source);
        _linkRepository.ExistsByUrlAsync(
                42,
                source.Url,
                null,
                Arg.Any<CancellationToken>())
            .Returns(false);
        _linkRepository.CreateAsync(Arg.Do<Link>(link =>
            {
                captured = link;
                link.Id = 91;
            }))
            .Returns(call => call.Arg<Link>());

        var result = await _service.CloneAsync(source.Id, currentUserId: 42);

        Assert.NotNull(captured);
        Assert.NotSame(source, captured);
        Assert.Equal(42, captured!.UserId);
        Assert.Equal(Visibility.Private, captured.Visibility);
        Assert.Null(captured.CategoryId);
        Assert.Equal(source.Url, captured.Url);
        Assert.Equal(source.Title, captured.Title);
        Assert.Equal(source.Note, captured.Note);
        Assert.Equal(source.Platform, captured.Platform);
        Assert.Equal(source.ThumbnailUrl, captured.ThumbnailUrl);
        Assert.Equal(source.LinkTags.Single().TagId, captured.LinkTags.Single().TagId);
        Assert.Equal(91, result.Id);
        Assert.Equal(Visibility.Private, result.Visibility);
        Assert.Equal("dotnet", Assert.Single(result.Tags));
    }

    [Fact]
    public async Task Clone_DuplicateUrlInCurrentUsersLibrary_ThrowsBadRequest()
    {
        var source = PublicLink();
        _linkRepository.GetPublicByIdWithDetailsAsync(
                source.Id,
                Arg.Any<CancellationToken>())
            .Returns(source);
        _linkRepository.ExistsByUrlAsync(
                42,
                source.Url,
                null,
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.CloneAsync(source.Id, currentUserId: 42));

        await _linkRepository.DidNotReceive().CreateAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task Clone_LinkNoLongerPublic_DoesNotCreateCopy()
    {
        _linkRepository.GetPublicByIdWithDetailsAsync(
                15,
                Arg.Any<CancellationToken>())
            .Returns((Link?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CloneAsync(15, currentUserId: 42));

        await _linkRepository.DidNotReceive().CreateAsync(Arg.Any<Link>());
    }

    private static Link PublicLink()
    {
        var tag = new Tag { Id = 3, Name = "dotnet" };
        return new Link
        {
            Id = 15,
            UserId = 7,
            User = new User { Id = 7, Username = "linh.nguyen" },
            Url = "https://github.com/dotnet/aspnetcore",
            Title = "ASP.NET Core security reference",
            Note = "A useful public note.",
            Platform = Platform.GitHub,
            ThumbnailUrl = null,
            Visibility = Visibility.Public,
            CreatedAt = new DateTime(2026, 7, 25, 0, 0, 0, DateTimeKind.Utc),
            LinkTags = new List<LinkTag>
            {
                new() { LinkId = 15, TagId = tag.Id, Tag = tag }
            }
        };
    }
}
