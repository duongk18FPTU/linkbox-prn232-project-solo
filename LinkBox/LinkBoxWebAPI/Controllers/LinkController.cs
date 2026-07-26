using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// CRUD and filtering for links owned by the authenticated user.
/// Every query is scoped by the user id from JWT claims.
/// </summary>
[Authorize]
public class LinkController : BaseApiController
{
    private readonly ILinkService _linkService;

    public LinkController(ILinkService linkService)
    {
        _linkService = linkService;
    }

    [HttpGet]
    public async Task<IActionResult> GetLinks(
        [FromQuery] LinkFilterDto filter,
        CancellationToken cancellationToken)
    {
        var page = await _linkService.GetUserLinksAsync(
            CurrentUserId,
            filter,
            cancellationToken);

        return OkResponse(page, "Links retrieved successfully.");
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLink(int id, CancellationToken cancellationToken)
    {
        var link = await _linkService.GetLinkByIdAsync(
            id,
            CurrentUserId,
            cancellationToken);

        return OkResponse(link, "Link retrieved successfully.");
    }

    [HttpPost]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> CreateLink(
        [FromBody] LinkCreateDto dto,
        CancellationToken cancellationToken)
    {
        var created = await _linkService.CreateLinkAsync(
            dto,
            CurrentUserId,
            cancellationToken);

        return CreatedResponse(
            nameof(GetLink),
            new { id = created.Id },
            created,
            "Link created successfully.");
    }

    [HttpPut("{id:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> UpdateLink(
        int id,
        [FromBody] LinkUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _linkService.UpdateLinkAsync(
            id,
            dto,
            CurrentUserId,
            cancellationToken);

        return OkResponse(updated, "Link updated successfully.");
    }

    [HttpPatch("{id:int}/visibility")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> UpdateVisibility(
        int id,
        [FromBody] LinkVisibilityUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _linkService.UpdateVisibilityAsync(
            id,
            dto,
            CurrentUserId,
            cancellationToken);

        return OkResponse(updated, "Link visibility updated successfully.");
    }

    [HttpDelete("{id:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> DeleteLink(int id, CancellationToken cancellationToken)
    {
        await _linkService.DeleteLinkAsync(id, CurrentUserId, cancellationToken);
        return OkResponse<object?>(null, "Link deleted successfully.");
    }
}
