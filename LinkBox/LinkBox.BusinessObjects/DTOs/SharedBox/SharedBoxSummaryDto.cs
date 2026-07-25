namespace LinkBox.BusinessObjects.DTOs.SharedBox;

public class SharedBoxSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OwnerId { get; set; }
    public string OwnerUsername { get; set; } = string.Empty;
    public bool IsOwner { get; set; }
    public int CollaboratorCount { get; set; }
    public int LinkCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
