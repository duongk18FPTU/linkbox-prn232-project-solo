namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OwnerId { get; set; }
    public string OwnerUsername { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public bool IsOwner { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<SharedBoxMemberDto> Members { get; set; } = new();
    public List<SharedBoxLinkDto> Links { get; set; } = new();
}
