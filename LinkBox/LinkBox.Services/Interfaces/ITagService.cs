using LinkBox.BusinessObjects.DTOs.Tag;

namespace LinkBox.Services.Interfaces;

public interface ITagService
{
    /// <summary>
    /// Returns tags whose normalized names start with <paramref name="query"/>.
    /// </summary>
    Task<List<TagDto>> SearchTagsAsync(string query, int limit = 10);

    /// <summary>
    /// Get-or-create tags by a list of raw names.
    /// Names are trimmed and lowercased before lookup/creation.
    /// </summary>
    Task<List<TagDto>> GetOrCreateTagsAsync(IEnumerable<string> tagNames);
}
