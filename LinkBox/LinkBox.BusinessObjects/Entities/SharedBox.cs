using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinkBox.BusinessObjects.Entities;

public class SharedBox
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [ForeignKey(nameof(Owner))]
    public int OwnerId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual User Owner { get; set; } = null!;
    public virtual ICollection<SharedBoxMember> Members { get; set; } = new List<SharedBoxMember>();
    public virtual ICollection<SharedBoxLink> SharedBoxLinks { get; set; } = new List<SharedBoxLink>();
}
