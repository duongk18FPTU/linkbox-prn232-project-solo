using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBox.Services.Interfaces;
using LinkBoxWebAPI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// Collaboration endpoints for shared boxes.
/// Access is always scoped by the authenticated user id from JWT claims.
/// </summary>
[Authorize]
public class SharedBoxController : BaseApiController
{
    private readonly ISharedBoxService _sharedBoxService;

    public SharedBoxController(ISharedBoxService sharedBoxService)
    {
        _sharedBoxService = sharedBoxService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSharedBoxes(
        [FromQuery] SharedBoxFilterDto filter,
        CancellationToken cancellationToken)
    {
        var boxes = await _sharedBoxService.GetUserSharedBoxesAsync(
            CurrentUserId,
            filter,
            cancellationToken);
        return OkResponse(boxes, "Shared boxes retrieved successfully.");
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetSharedBox(
        int id,
        CancellationToken cancellationToken)
    {
        var box = await _sharedBoxService.GetSharedBoxByIdAsync(
            id,
            CurrentUserId,
            cancellationToken);
        return OkResponse(box, "Shared box retrieved successfully.");
    }

    [HttpPost]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> CreateSharedBox(
        [FromBody] SharedBoxCreateDto dto,
        CancellationToken cancellationToken)
    {
        var created = await _sharedBoxService.CreateSharedBoxAsync(
            dto,
            CurrentUserId,
            cancellationToken);
        return CreatedResponse(
            nameof(GetSharedBox),
            new { id = created.Id },
            created,
            "Shared box created successfully.");
    }

    [HttpPut("{id:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> UpdateSharedBox(
        int id,
        [FromBody] SharedBoxUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _sharedBoxService.UpdateSharedBoxAsync(
            id,
            dto,
            CurrentUserId,
            cancellationToken);
        return OkResponse(updated, "Shared box updated successfully.");
    }

    [HttpDelete("{id:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> DeleteSharedBox(
        int id,
        CancellationToken cancellationToken)
    {
        await _sharedBoxService.DeleteSharedBoxAsync(
            id,
            CurrentUserId,
            cancellationToken);
        return OkResponse<object?>(
            null,
            "Shared box deleted. Personal links were preserved.");
    }

    [HttpPost("{id:int}/members")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> InviteMember(
        int id,
        [FromBody] SharedBoxInviteDto dto,
        CancellationToken cancellationToken)
    {
        var member = await _sharedBoxService.InviteMemberAsync(
            id,
            dto,
            CurrentUserId,
            cancellationToken);
        return CreatedResponse(
            nameof(GetSharedBox),
            new { id },
            member,
            "Member added successfully.");
    }

    [HttpDelete("{id:int}/members/{memberUserId:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> RemoveMember(
        int id,
        int memberUserId,
        CancellationToken cancellationToken)
    {
        await _sharedBoxService.RemoveMemberAsync(
            id,
            memberUserId,
            CurrentUserId,
            cancellationToken);
        return OkResponse<object?>(null, "Member removed successfully.");
    }

    [HttpPost("{id:int}/leave")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> LeaveSharedBox(
        int id,
        CancellationToken cancellationToken)
    {
        await _sharedBoxService.LeaveSharedBoxAsync(
            id,
            CurrentUserId,
            cancellationToken);
        return OkResponse<object?>(null, "You left the shared box.");
    }

    [HttpPost("{id:int}/links")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> AddLink(
        int id,
        [FromBody] SharedBoxAddLinkDto dto,
        CancellationToken cancellationToken)
    {
        var link = await _sharedBoxService.AddLinkAsync(
            id,
            dto,
            CurrentUserId,
            cancellationToken);
        return CreatedResponse(
            nameof(GetSharedBox),
            new { id },
            link,
            "Link added to the shared box.");
    }

    [HttpDelete("{id:int}/links/{linkId:int}")]
    [EnableRateLimiting(ApiRateLimitPolicies.Interaction)]
    public async Task<IActionResult> RemoveLink(
        int id,
        int linkId,
        CancellationToken cancellationToken)
    {
        await _sharedBoxService.RemoveLinkAsync(
            id,
            linkId,
            CurrentUserId,
            cancellationToken);
        return OkResponse<object?>(
            null,
            "Link removed from the shared box. The personal link was preserved.");
    }
}
