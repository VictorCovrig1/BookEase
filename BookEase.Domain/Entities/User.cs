using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("USERS")]
public partial class User
{
    [Key]
    [Column("USER_ID")]
    public int UserId { get; set; }

    [Column("FIRSTNAME")]
    [StringLength(50)]
    public string Firstname { get; set; } = null!;

    [Column("LASTNAME")]
    [StringLength(50)]
    public string Lastname { get; set; } = null!;

    [Column("PASSWORD")]
    [StringLength(100)]
    public string Password { get; set; } = null!;

    [Column("BIRTH_DATE")]
    [StringLength(50)]
    public string BirthDate { get; set; } = null!;

    [Column("USERNAME")]
    [StringLength(50)]
    public string Username { get; set; } = null!;

    [Column("EMAIL")]
    [StringLength(200)]
    public string Email { get; set; } = null!;

    [Column("PHONE")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [Column("ROLE_ID")]
    public int RoleId { get; set; }

    [Column("IS_ACTIVATED")]
    public bool IsActivated { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [ForeignKey("RoleId")]
    [InverseProperty("Users")]
    public virtual Role Role { get; set; } = null!;
}
