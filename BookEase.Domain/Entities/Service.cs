using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BookEase.BookEase.Domain.Entities;

[Table("SERVICES")]
public partial class Service
{
    [Key]
    [Column("SERVICE_ID")]
    public int ServiceId { get; set; }

    [Column("ENTITY_ID")]
    public int EntityId { get; set; }

    [Column("SERVICE_NAME")]
    [StringLength(100)]
    public string ServiceName { get; set; } = null!;

    [Column("DESCRIPTION", TypeName = "text")]
    public string? Description { get; set; }

    [InverseProperty("Service")]
    public virtual ICollection<Specialist> Specialists { get; set; } = new List<Specialist>();
}
