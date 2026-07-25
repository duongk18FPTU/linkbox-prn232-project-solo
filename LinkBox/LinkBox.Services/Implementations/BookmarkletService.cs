using LinkBox.BusinessObjects.DTOs.Bookmarklet;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Helpers;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class BookmarkletService : IBookmarkletService
{
    private readonly ILinkRepository _linkRepository;

    public BookmarkletService(ILinkRepository linkRepository)
    {
        _linkRepository = linkRepository;
    }

    public async Task<BookmarkletCaptureDto> PrepareCaptureAsync(
        BookmarkletCaptureRequestDto request,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var normalizedUrl = UrlNormalizer.NormalizeHttpUrl(request.Url)
            ?? throw new BadRequestException(
                "URL must be an absolute http or https address.");

        if (normalizedUrl.Length > 2048)
        {
            throw new BadRequestException("URL must not exceed 2048 characters.");
        }

        var platform = PlatformDetector.DetectPlatform(normalizedUrl);
        var isAlreadySaved = await _linkRepository.ExistsByUrlAsync(
            userId,
            normalizedUrl,
            cancellationToken: cancellationToken);

        return new BookmarkletCaptureDto
        {
            Url = normalizedUrl,
            Platform = platform,
            PlatformName = platform.ToString(),
            IsAlreadySaved = isAlreadySaved
        };
    }
}
