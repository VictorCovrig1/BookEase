using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("APPOINTMENTS_CALENDAR")]
public partial class AppointmentsCalendar
{
    [Key]
    [Column("DAY_OF_MONTH")]
    public int DayOfMonth { get; set; }

    [Key]
    [Column("MONTH")]
    public byte Month { get; set; }

    [Key]
    [Column("YEAR")]
    public byte Year { get; set; }

    [Key]
    [Column("SPECIALIST_ID")]
    public int SpecialistId { get; set; }

    [Column("WORKING_HOURS")]
    [StringLength(200)]
    public string WorkingHours { get; set; } = null!;

    [ForeignKey("SpecialistId")]
    [InverseProperty("AppointmentsCalendars")]
    public virtual Specialist Specialist { get; set; } = null!;
}
