using LinkBox.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// Tag search and get-or-create endpoint.
/// Search is open to any authenticated user.
/// </summary>
[Authorize]
public class TagController : BaseApiController
{
    private readonly ITagService _tagService;

    public TagController(ITagService tagService)
    {
        _tagService = tagService;
    }

    /// <summary>
    /// Returns up to 10 tags whose names start with <paramref name="q"/> (case-insensitive).
    /// Returns an empty list when query is blank.
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] int limit = 10)
    {
        if (string.IsNullOrWhiteSpace(q))
            return OkResponse(new List<object>(), "No query provided.");

        if (limit < 1 || limit > 50) limit = 10;

        var tags = await _tagService.SearchTagsAsync(q, limit);
        return OkResponse(tags, $"Found {tags.Count} tag(s).");
    }
}
