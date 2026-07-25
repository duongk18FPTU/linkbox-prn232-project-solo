using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.Repositories.Interfaces;

public interface ILinkRepository
{
    Task<List<Link>> GetAllAsync();
    Task<Link?> GetByIdAsync(int id);
    Task<Link?> GetByIdWithDetailsAsync(int id);
    Task<List<Link>> GetByUserIdAsync(int userId);
    Task<List<Link>> GetPublicLinksAsync();
    Task<List<Link>> SearchAsync(int userId, string? keyword, int? categoryId, Platform? platform);
    Task<Link> CreateAsync(Link link);
    Task UpdateAsync(Link link);
    Task DeleteAsync(Link link);
}
