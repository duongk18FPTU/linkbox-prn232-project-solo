using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinkBox.BusinessObjects.Entities;

public class SharedBoxLink
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(SharedBox))]
    public int SharedBoxId { get; set; }

    [ForeignKey(nameof(Link))]
    public int LinkId { get; set; }

    [ForeignKey(nameof(AddedByUser))]
    public int AddedByUserId { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual SharedBox SharedBox { get; set; } = null!;
    public virtual Link Link { get; set; } = null!;
    public virtual User AddedByUser { get; set; } = null!;
}
