using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Embed;

namespace LinkBox.Services.Interfaces;

public interface IEmbedService
{
    Task<LinkEmbedPreviewDto> GetPreviewAsync(
        int linkId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<EmbedCatalogItemDto>> GetPublicCatalogAsync(
        PaginationFilter filter,
        CancellationToken cancellationToken = default);
}
