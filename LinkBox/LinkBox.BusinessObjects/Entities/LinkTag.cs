using System.ComponentModel.DataAnnotations.Schema;

namespace LinkBox.BusinessObjects.Entities;

public class LinkTag
{
    [ForeignKey(nameof(Link))]
    public int LinkId { get; set; }

    [ForeignKey(nameof(Tag))]
    public int TagId { get; set; }

    // Navigation properties
    public virtual Link Link { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
}
