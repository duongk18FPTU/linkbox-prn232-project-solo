using LinkBox.BusinessObjects.DTOs.Tag;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class TagService : ITagService
{
    private readonly ITagRepository _tagRepository;

    public TagService(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public async Task<List<TagDto>> SearchTagsAsync(string query, int limit = 10)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<TagDto>();

        var tags = await _tagRepository.SearchAsync(query.Trim(), limit);
        return tags.Select(t => new TagDto { Id = t.Id, Name = t.Name }).ToList();
    }

    public async Task<List<TagDto>> GetOrCreateTagsAsync(IEnumerable<string> tagNames)
    {
        var result = new List<TagDto>();
        foreach (var name in tagNames.Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            var tag = await _tagRepository.GetOrCreateAsync(name.Trim().ToLowerInvariant());
            result.Add(new TagDto { Id = tag.Id, Name = tag.Name });
        }
        return result;
    }
}
