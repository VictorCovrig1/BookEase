using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("SPECIALISTS")]
public partial class Specialist
{
    [Key]
    [Column("SPECIALIST_ID")]
    public int SpecialistId { get; set; }

    [Column("SERVICE_ID")]
    public int ServiceId { get; set; }

    [Column("FIRST_NAME")]
    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [Column("LAST_NAME")]
    [StringLength(50)]
    public string LastName { get; set; } = null!;

    [InverseProperty("Specialist")]
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [InverseProperty("Specialist")]
    public virtual ICollection<AppointmentsCalendar> AppointmentsCalendars { get; set; } = new List<AppointmentsCalendar>();

    [ForeignKey("ServiceId")]
    [InverseProperty("Specialists")]
    public virtual Service Service { get; set; } = null!;
}
