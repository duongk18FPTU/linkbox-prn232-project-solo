using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// Resolves safe, allowlisted inline previews for links visible to the authenticated user.
/// </summary>
[Authorize]
public class EmbedController : BaseApiController
{
    private readonly IEmbedService _embedService;

    public EmbedController(IEmbedService embedService)
    {
        _embedService = embedService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPreview(
        int id,
        CancellationToken cancellationToken)
    {
        var preview = await _embedService.GetPreviewAsync(
            id,
            CurrentUserId,
            cancellationToken);

        return OkResponse(preview, "Embed preview retrieved successfully.");
    }

    [HttpGet("public")]
    public async Task<IActionResult> GetPublicCatalog(
        [FromQuery] PaginationFilter filter,
        CancellationToken cancellationToken)
    {
        var page = await _embedService.GetPublicCatalogAsync(
            filter,
            cancellationToken);

        return OkResponse(page, "Public embed catalog retrieved successfully.");
    }
}
