using LinkBox.BusinessObjects.DTOs.Bookmarklet;

namespace LinkBox.Services.Interfaces;

public interface IBookmarkletService
{
    Task<BookmarkletCaptureDto> PrepareCaptureAsync(
        BookmarkletCaptureRequestDto request,
        int userId,
        CancellationToken cancellationToken = default);
}
