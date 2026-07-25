using LinkBox.BusinessObjects.DTOs.Bookmarklet;
using LinkBox.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkBoxWebAPI.Controllers;

/// <summary>
/// Validates browser-captured URLs for the authenticated user.
/// The bookmarklet itself never receives or stores the user's JWT.
/// </summary>
[Authorize]
public class BookmarkletController : BaseApiController
{
    private readonly IBookmarkletService _bookmarkletService;

    public BookmarkletController(IBookmarkletService bookmarkletService)
    {
        _bookmarkletService = bookmarkletService;
    }

    [HttpPost("capture")]
    public async Task<IActionResult> PrepareCapture(
        [FromBody] BookmarkletCaptureRequestDto request,
        CancellationToken cancellationToken)
    {
        var capture = await _bookmarkletService.PrepareCaptureAsync(
            request,
            CurrentUserId,
            cancellationToken);

        return OkResponse(capture, "Captured URL validated successfully.");
    }
}
