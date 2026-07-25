using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LinkBox.BusinessObjects.Enums;

namespace LinkBox.BusinessObjects.Entities;

public class Link
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(2048)]
    public string Url { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Note { get; set; }

    public Platform Platform { get; set; } = Platform.Other;

    [MaxLength(2048)]
    public string? ThumbnailUrl { get; set; }

    public Visibility Visibility { get; set; } = Visibility.Private;

    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    [ForeignKey(nameof(Category))]
    public int? CategoryId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Category? Category { get; set; }
    public virtual ICollection<LinkTag> LinkTags { get; set; } = new List<LinkTag>();
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    public virtual ICollection<SharedBoxLink> SharedBoxLinks { get; set; } = new List<SharedBoxLink>();
}
