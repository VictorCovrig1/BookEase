using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("ENTITIES")]
public partial class Entity
{
    [Key]
    [Column("ENTITY_ID")]
    public int EntityId { get; set; }

    [Column("CATEGORY_ID")]
    public int CategoryId { get; set; }

    [Column("ENTITY_NAME")]
    [StringLength(50)]
    public string EntityName { get; set; } = null!;

    [ForeignKey("CategoryId")]
    [InverseProperty("Entities")]
    public virtual Category Category { get; set; } = null!;
}
