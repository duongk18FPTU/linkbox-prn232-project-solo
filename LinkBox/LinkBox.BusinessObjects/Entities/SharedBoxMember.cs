using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinkBox.BusinessObjects.Entities;

public class SharedBoxMember
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(SharedBox))]
    public int SharedBoxId { get; set; }

    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual SharedBox SharedBox { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
