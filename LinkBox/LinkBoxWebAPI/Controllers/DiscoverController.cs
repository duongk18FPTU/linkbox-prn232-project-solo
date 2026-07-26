using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// Authenticated community access to public links.
/// Every operation rechecks public visibility at the server boundary.
/// </summary>
[Authorize]
public class DiscoverController : BaseApiController
{
    private readonly IDiscoverService _discoverService;

    public DiscoverController(IDiscoverService discoverService)
    {
        _discoverService = discoverService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPublicLinks(
        [FromQuery] DiscoverFilterDto filter,
        CancellationToken cancellationToken)
    {
        var page = await _discoverService.GetPublicLinksAsync(
            filter,
            CurrentUserId,
            cancellationToken);

        return OkResponse(page, "Public links retrieved successfully.");
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPublicLink(
        int id,
        CancellationToken cancellationToken)
    {
        var link = await _discoverService.GetPublicLinkAsync(
            id,
            CurrentUserId,
            cancellationToken);

        return OkResponse(link, "Public link retrieved successfully.");
    }

    [HttpPut("{id:int}/like")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> Like(
        int id,
        CancellationToken cancellationToken)
    {
        var status = await _discoverService.LikeAsync(
            id,
            CurrentUserId,
            cancellationToken);

        return OkResponse(status, "Link liked.");
    }

    [HttpDelete("{id:int}/like")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> Unlike(
        int id,
        CancellationToken cancellationToken)
    {
        var status = await _discoverService.UnlikeAsync(
            id,
            CurrentUserId,
            cancellationToken);

        return OkResponse(status, "Link unliked.");
    }

    [HttpPost("{id:int}/clone")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> Clone(
        int id,
        CancellationToken cancellationToken)
    {
        LinkDetailDto clone = await _discoverService.CloneAsync(
            id,
            CurrentUserId,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<LinkDetailDto>.SuccessResponse(
                clone,
                "Link copied to My Links as Private."));
    }
}
