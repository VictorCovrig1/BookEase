using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("ROLES")]
public partial class Role
{
    [Key]
    [Column("ROLE_ID")]
    public int RoleId { get; set; }

    [Column("ROLE_NAME")]
    [StringLength(20)]
    public string RoleName { get; set; } = null!;

    [InverseProperty("Role")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
