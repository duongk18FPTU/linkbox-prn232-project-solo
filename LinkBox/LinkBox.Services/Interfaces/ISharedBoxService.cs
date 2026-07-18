using LinkBox.BusinessObjects.Entities;

namespace LinkBox.Services.Interfaces;

public interface ISharedBoxService
{
    Task<List<SharedBox>> GetUserSharedBoxesAsync(int userId);
    Task<SharedBox?> GetSharedBoxByIdAsync(int id, int userId);
    Task<SharedBox> CreateSharedBoxAsync(string name, string? description, int ownerId);
    Task<bool> AddMemberAsync(int sharedBoxId, string memberEmail, int ownerId);
    Task<bool> AddLinkAsync(int sharedBoxId, string url, string title, string? note, int userId);
    Task<bool> RemoveLinkAsync(int sharedBoxId, int linkId, int userId);
}
