using LinkBox.BusinessObjects.Entities;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Implementations;
using NSubstitute;

namespace LinkBox.Tests;

public class TagServiceTests
{
    private readonly ITagRepository _tagRepo;
    private readonly TagService _tagService;

    public TagServiceTests()
    {
        _tagRepo = Substitute.For<ITagRepository>();
        _tagService = new TagService(_tagRepo);
    }

    [Fact]
    public async Task SearchTags_EmptyQuery_ReturnsEmptyList()
    {
        var result = await _tagService.SearchTagsAsync("   ");
        Assert.Empty(result);
    }

    [Fact]
    public async Task SearchTags_ValidQuery_DelegatesToRepository()
    {
        var tags = new List<Tag> { new() { Id = 1, Name = "dotnet" } };
        _tagRepo.SearchAsync("dot", 10).Returns(tags);

        var result = await _tagService.SearchTagsAsync("dot");

        Assert.Single(result);
        Assert.Equal("dotnet", result[0].Name);
    }

    [Fact]
    public async Task GetOrCreateTags_TrimsAndNormalizesNames()
    {
        var tag = new Tag { Id = 1, Name = "csharp" };
        _tagRepo.GetOrCreateAsync("csharp").Returns(tag);

        var result = await _tagService.GetOrCreateTagsAsync(new[] { "  csharp  ", "" });

        Assert.Single(result);
        Assert.Equal("csharp", result[0].Name);
    }
}
