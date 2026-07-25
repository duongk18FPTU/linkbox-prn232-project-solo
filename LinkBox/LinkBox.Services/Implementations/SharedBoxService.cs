using LinkBox.BusinessObjects.Entities;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class SharedBoxService : ISharedBoxService
{
    private readonly ISharedBoxRepository _sharedBoxRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILinkRepository _linkRepository;

    public SharedBoxService(
        ISharedBoxRepository sharedBoxRepository,
        IUserRepository userRepository,
        ILinkRepository linkRepository)
    {
        _sharedBoxRepository = sharedBoxRepository;
        _userRepository = userRepository;
        _linkRepository = linkRepository;
    }

    public async Task<List<SharedBox>> GetUserSharedBoxesAsync(int userId)
    {
        return await _sharedBoxRepository.GetByMemberUserIdAsync(userId);
    }

    public async Task<SharedBox?> GetSharedBoxByIdAsync(int id, int userId)
    {
        var box = await _sharedBoxRepository.GetByIdWithDetailsAsync(id);
        if (box == null) return null;

        // Check if user is owner or member
        if (box.OwnerId != userId && !box.Members.Any(m => m.UserId == userId))
        {
            return null;
        }

        return box;
    }

    public async Task<SharedBox> CreateSharedBoxAsync(string name, string? description, int ownerId)
    {
        var box = new SharedBox
        {
            Name = name,
            Description = description,
            OwnerId = ownerId
        };
        return await _sharedBoxRepository.CreateAsync(box);
    }

    public async Task<bool> AddMemberAsync(int sharedBoxId, string memberEmail, int ownerId)
    {
        var box = await _sharedBoxRepository.GetByIdWithDetailsAsync(sharedBoxId);
        if (box == null || box.OwnerId != ownerId) return false;

        var memberUser = await _userRepository.GetByEmailAsync(memberEmail);
        if (memberUser == null) return false;

        // Check if already a member
        if (box.Members.Any(m => m.UserId == memberUser.Id)) return true;

        box.Members.Add(new SharedBoxMember
        {
            SharedBoxId = sharedBoxId,
            UserId = memberUser.Id
        });

        await _sharedBoxRepository.UpdateAsync(box);
        return true;
    }

    public async Task<bool> AddLinkAsync(int sharedBoxId, string url, string title, string? note, int userId)
    {
        var box = await _sharedBoxRepository.GetByIdWithDetailsAsync(sharedBoxId);
        if (box == null) return false;

        // Check permission
        if (box.OwnerId != userId && !box.Members.Any(m => m.UserId == userId)) return false;

        // Verify if link already exists in box
        if (box.SharedBoxLinks.Any(sbl => sbl.Link.Url == url)) return true;

        // Create standalone link first
        var link = new Link
        {
            Url = url,
            Title = title,
            Note = note,
            UserId = userId,
            Visibility = LinkBox.BusinessObjects.Enums.Visibility.Private
        };

        var createdLink = await _linkRepository.CreateAsync(link);

        box.SharedBoxLinks.Add(new SharedBoxLink
        {
            SharedBoxId = sharedBoxId,
            LinkId = createdLink.Id,
            AddedByUserId = userId
        });

        await _sharedBoxRepository.UpdateAsync(box);
        return true;
    }

    public async Task<bool> RemoveLinkAsync(int sharedBoxId, int linkId, int userId)
    {
        var box = await _sharedBoxRepository.GetByIdWithDetailsAsync(sharedBoxId);
        if (box == null) return false;

        // Check permission: Owner or the one who added the link
        var linkToRemove = box.SharedBoxLinks.FirstOrDefault(sbl => sbl.LinkId == linkId);
        if (linkToRemove == null) return false;

        if (box.OwnerId != userId && linkToRemove.AddedByUserId != userId) return false;

        box.SharedBoxLinks.Remove(linkToRemove);
        await _sharedBoxRepository.UpdateAsync(box);
        return true;
    }
}
