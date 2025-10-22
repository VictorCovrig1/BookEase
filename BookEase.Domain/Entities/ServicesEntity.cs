using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("SERVICES_ENTITIES")]
public partial class ServicesEntity
{
    [Column("ENTITY_ID")]
    public int EntityId { get; set; }

    [Column("SERVICE_ID")]
    public int ServiceId { get; set; }

    [ForeignKey("EntityId")]
    public virtual Entity Entity { get; set; } = null!;

    [ForeignKey("ServiceId")]
    public virtual Service Service { get; set; } = null!;
}
