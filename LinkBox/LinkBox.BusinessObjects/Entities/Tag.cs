using System.ComponentModel.DataAnnotations;

namespace LinkBox.BusinessObjects.Entities;

public class Tag
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<LinkTag> LinkTags { get; set; } = new List<LinkTag>();
}
