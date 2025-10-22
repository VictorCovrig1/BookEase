using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("CATEGORIES")]
public partial class Category
{
    [Key]
    [Column("CATEGORY_ID")]
    public int CategoryId { get; set; }

    [Column("CATEGORY_NAME")]
    [StringLength(50)]
    public string CategoryName { get; set; } = null!;

    [Column("DESCRIPTION", TypeName = "text")]
    public string? Description { get; set; }

    [InverseProperty("Category")]
    public virtual ICollection<Entity> Entities { get; set; } = new List<Entity>();
}
