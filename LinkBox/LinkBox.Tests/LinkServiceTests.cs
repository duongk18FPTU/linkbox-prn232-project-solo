using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class LinkServiceTests
{
    private readonly ILinkRepository _linkRepository;
    private readonly ITagRepository _tagRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly LinkService _service;

    public LinkServiceTests()
    {
        _linkRepository = Substitute.For<ILinkRepository>();
        _tagRepository = Substitute.For<ITagRepository>();
        _categoryRepository = Substitute.For<ICategoryRepository>();
        _service = new LinkService(
            _linkRepository,
            _tagRepository,
            _categoryRepository);
    }

    [Fact]
    public async Task GetLinkById_OtherUsersPrivateLink_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.GetLinkByIdAsync(15, userId: 2));

        await _linkRepository.Received(1).GetOwnedByIdWithDetailsAsync(
            15,
            2,
            Arg.Any<CancellationToken>());
        await _linkRepository.DidNotReceive().GetByIdWithDetailsAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task UpdateLink_OtherUsersPrivateLink_ThrowsNotFound()
    {
        var dto = new LinkUpdateDto
        {
            Url = "https://example.com/updated",
            Title = "Updated",
            Visibility = Visibility.Private
        };

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.UpdateLinkAsync(15, dto, userId: 2));

        await _linkRepository.DidNotReceive().UpdateAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task DeleteLink_OtherUsersPrivateLink_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.DeleteLinkAsync(15, userId: 2));

        await _linkRepository.DidNotReceive().DeleteAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task CreateLink_CategoryOwnedByAnotherUser_ThrowsNotFound()
    {
        _categoryRepository.GetOwnedByIdAsync(
                8,
                1,
                Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var dto = ValidCreateDto();
        dto.CategoryId = 8;

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CreateLinkAsync(dto, userId: 1));

        await _categoryRepository.Received(1).GetOwnedByIdAsync(
            8,
            1,
            Arg.Any<CancellationToken>());
        await _linkRepository.DidNotReceive().CreateAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task CreateLink_DuplicateNormalizedUrl_ThrowsBadRequest()
    {
        _linkRepository.ExistsByUrlAsync(
                1,
                "https://example.com/",
                null,
                Arg.Any<CancellationToken>())
            .Returns(true);

        var dto = ValidCreateDto();
        dto.Url = "HTTPS://Example.com:443";

        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.CreateLinkAsync(dto, userId: 1));

        Assert.Contains("already saved", exception.Message, StringComparison.OrdinalIgnoreCase);
        await _linkRepository.DidNotReceive().CreateAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task CreateLink_InvalidUrl_ThrowsBadRequest()
    {
        var dto = ValidCreateDto();
        dto.Url = "ftp://example.com/file";

        await Assert.ThrowsAsync<BadRequestException>(() =>
            _service.CreateLinkAsync(dto, userId: 1));

        await _linkRepository.DidNotReceive().CreateAsync(Arg.Any<Link>());
    }

    [Fact]
    public async Task CreateLink_YouTubeUrl_DetectsPlatformThumbnailAndNormalizesTags()
    {
        Link? captured = null;
        _linkRepository.ExistsByUrlAsync(
                1,
                Arg.Any<string>(),
                null,
                Arg.Any<CancellationToken>())
            .Returns(false);
        _tagRepository.GetOrCreateAsync("dotnet")
            .Returns(new Tag { Id = 3, Name = "dotnet" });
        _linkRepository.CreateAsync(Arg.Do<Link>(link =>
            {
                captured = link;
                link.Id = 22;
            }))
            .Returns(call => call.Arg<Link>());

        var dto = ValidCreateDto();
        dto.Url = "https://youtu.be/dQw4w9WgXcQ";
        dto.Tags = new List<string> { " DotNet ", "dotnet", "" };

        var result = await _service.CreateLinkAsync(dto, userId: 1);

        Assert.NotNull(captured);
        Assert.Equal(Platform.YouTube, captured!.Platform);
        Assert.Equal(
            "https://img.youtube.com/vi/dQw4w9WgXcQ/hqdefault.jpg",
            captured.ThumbnailUrl);
        Assert.Single(captured.LinkTags);
        Assert.Equal("dotnet", result.Tags.Single());
    }

    [Fact]
    public async Task CreateLink_YouTubeWithoutVideoId_UsesThumbnailFallback()
    {
        Link? captured = null;
        _linkRepository.ExistsByUrlAsync(
                1,
                Arg.Any<string>(),
                null,
                Arg.Any<CancellationToken>())
            .Returns(false);
        _linkRepository.CreateAsync(Arg.Do<Link>(link =>
            {
                captured = link;
                link.Id = 23;
            }))
            .Returns(call => call.Arg<Link>());

        var dto = ValidCreateDto();
        dto.Url = "https://www.youtube.com/channel/example";

        await _service.CreateLinkAsync(dto, userId: 1);

        Assert.NotNull(captured);
        Assert.Equal(Platform.YouTube, captured!.Platform);
        Assert.Null(captured.ThumbnailUrl);
    }

    [Fact]
    public async Task GetUserLinks_CombinedFilter_PassesOwnerAndAllFiltersToRepository()
    {
        var filter = new LinkFilterDto
        {
            SearchKeyword = "architecture",
            CategoryId = 4,
            Tag = "dotnet",
            Platform = Platform.YouTube,
            Visibility = Visibility.Private,
            PageIndex = 2,
            PageSize = 12
        };
        var entity = new Link
        {
            Id = 31,
            UserId = 7,
            Url = "https://example.com/",
            Title = "Architecture",
            Platform = Platform.Other,
            Visibility = Visibility.Private
        };
        _linkRepository.GetOwnedPageAsync(
                7,
                filter,
                Arg.Any<CancellationToken>())
            .Returns(new PagedResponse<Link>(new List<Link> { entity }, 13, 2, 12));

        var result = await _service.GetUserLinksAsync(7, filter);

        Assert.Single(result.Items);
        Assert.Equal(13, result.TotalCount);
        Assert.Equal(2, result.PageIndex);
        await _linkRepository.Received(1).GetOwnedPageAsync(
            7,
            filter,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteLink_UsesOwnerScopedLookup()
    {
        var link = new Link { Id = 44, UserId = 5, Url = "https://example.com/", Title = "Owned" };
        _linkRepository.GetOwnedByIdWithDetailsAsync(
                44,
                5,
                Arg.Any<CancellationToken>())
            .Returns(link);

        await _service.DeleteLinkAsync(44, userId: 5);

        await _linkRepository.Received(1).DeleteAsync(link);
    }

    [Fact]
    public async Task UpdateLink_NewUrl_RecalculatesPlatformAndThumbnail()
    {
        var link = new Link
        {
            Id = 52,
            UserId = 5,
            Url = "https://example.com/",
            Title = "Old",
            Platform = Platform.Other
        };
        _linkRepository.GetOwnedByIdWithDetailsAsync(
                52,
                5,
                Arg.Any<CancellationToken>())
            .Returns(link);
        _linkRepository.ExistsByUrlAsync(
                5,
                Arg.Any<string>(),
                52,
                Arg.Any<CancellationToken>())
            .Returns(false);

        var dto = new LinkUpdateDto
        {
            Url = "https://github.com/dotnet/aspnetcore",
            Title = "ASP.NET Core",
            Visibility = Visibility.Private
        };

        var result = await _service.UpdateLinkAsync(52, dto, userId: 5);

        Assert.Equal(Platform.GitHub, link.Platform);
        Assert.Null(link.ThumbnailUrl);
        Assert.Equal("ASP.NET Core", result.Title);
        Assert.NotNull(link.UpdatedAt);
        await _linkRepository.Received(1).UpdateAsync(link);
    }

    [Fact]
    public async Task UpdateLink_ReplacesObsoleteTagsWithNormalizedSet()
    {
        var oldTag = new Tag { Id = 1, Name = "old" };
        var link = new Link
        {
            Id = 60,
            UserId = 5,
            Url = "https://example.com/",
            Title = "Tagged",
            Platform = Platform.Other,
            LinkTags = new List<LinkTag>
            {
                new() { LinkId = 60, TagId = 1, Tag = oldTag }
            }
        };
        _linkRepository.GetOwnedByIdWithDetailsAsync(
                60,
                5,
                Arg.Any<CancellationToken>())
            .Returns(link);
        _linkRepository.ExistsByUrlAsync(
                5,
                Arg.Any<string>(),
                60,
                Arg.Any<CancellationToken>())
            .Returns(false);
        _tagRepository.GetOrCreateAsync("new")
            .Returns(new Tag { Id = 2, Name = "new" });

        var dto = new LinkUpdateDto
        {
            Url = "https://example.com/",
            Title = "Tagged",
            Visibility = Visibility.Private,
            Tags = new List<string> { " New ", "new" }
        };

        var result = await _service.UpdateLinkAsync(60, dto, userId: 5);

        Assert.Single(link.LinkTags);
        Assert.Equal(2, link.LinkTags.Single().TagId);
        Assert.Equal("new", result.Tags.Single());
    }

    [Fact]
    public async Task UpdateVisibility_Owner_PublishesLinkWithoutChangingContent()
    {
        var link = new Link
        {
            Id = 70,
            UserId = 5,
            Url = "https://example.com/",
            Title = "Owned",
            Note = "Keep this note",
            Platform = Platform.Other,
            Visibility = Visibility.Private
        };
        _linkRepository.GetOwnedByIdWithDetailsAsync(
                70,
                5,
                Arg.Any<CancellationToken>())
            .Returns(link);

        var result = await _service.UpdateVisibilityAsync(
            70,
            new LinkVisibilityUpdateDto { Visibility = Visibility.Public },
            userId: 5);

        Assert.Equal(Visibility.Public, result.Visibility);
        Assert.Equal("Owned", result.Title);
        Assert.Equal("Keep this note", result.Note);
        Assert.NotNull(link.UpdatedAt);
        await _linkRepository.Received(1).UpdateAsync(link);
    }

    [Fact]
    public async Task UpdateVisibility_OtherUsersLink_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.UpdateVisibilityAsync(
                70,
                new LinkVisibilityUpdateDto { Visibility = Visibility.Public },
                userId: 99));

        await _linkRepository.DidNotReceive().UpdateAsync(Arg.Any<Link>());
    }

    private static LinkCreateDto ValidCreateDto() => new()
    {
        Url = "https://example.com",
        Title = "Useful reference",
        Visibility = Visibility.Private
    };
}
