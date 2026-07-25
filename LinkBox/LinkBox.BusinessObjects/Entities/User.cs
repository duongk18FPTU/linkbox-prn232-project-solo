using System.ComponentModel.DataAnnotations;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.Entities;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<Link> Links { get; set; } = new List<Link>();
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    public virtual ICollection<SharedBox> OwnedSharedBoxes { get; set; } = new List<SharedBox>();
    public virtual ICollection<SharedBoxMember> SharedBoxMemberships { get; set; } = new List<SharedBoxMember>();
}
