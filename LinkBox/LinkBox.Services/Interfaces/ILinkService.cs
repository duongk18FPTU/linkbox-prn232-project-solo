using LinkBox.BusinessObjects.DTOs.Link;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.Services.Interfaces;

public interface ILinkService
{
    Task<List<LinkResponseDto>> GetUserLinksAsync(int userId);
    Task<List<LinkResponseDto>> GetPublicLinksAsync(int currentUserId);
    Task<LinkResponseDto?> GetLinkByIdAsync(int id, int currentUserId);
    Task<LinkResponseDto> CreateLinkAsync(LinkCreateDto createDto, int userId);
    Task<bool> UpdateLinkAsync(int id, LinkUpdateDto updateDto, int userId);
    Task<bool> DeleteLinkAsync(int id, int userId);
    Task<List<LinkResponseDto>> SearchLinksAsync(int userId, string? keyword, int? categoryId, Platform? platform);
    Task<bool> ToggleLikeAsync(int linkId, int userId);
}
