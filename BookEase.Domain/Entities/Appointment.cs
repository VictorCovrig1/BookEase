using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("APPOINTMENTS")]
public partial class Appointment
{
    [Key]
    [Column("APPOINTMENT_ID")]
    public int AppointmentId { get; set; }

    [Column("USER_ID")]
    public int UserId { get; set; }

    [Column("SPECIALIST_ID")]
    public int SpecialistId { get; set; }

    [Column("DATETIME", TypeName = "datetime")]
    public DateTime Datetime { get; set; }

    [Column("IS_CANCELLED")]
    public bool IsCancelled { get; set; }

    [Column("REMINDER_TIME", TypeName = "datetime")]
    public DateTime ReminderTime { get; set; }

    [Column("APPOINTMENT_FREQUENCY")]
    [StringLength(100)]
    public string AppointmentFrequency { get; set; } = null!;

    [Column("IS_RESCHEDULED")]
    public bool IsRescheduled { get; set; }

    [Column("COMMENT", TypeName = "text")]
    public string? Comment { get; set; }

    [InverseProperty("Appointment")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("SpecialistId")]
    [InverseProperty("Appointments")]
    public virtual Specialist Specialist { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Appointments")]
    public virtual User User { get; set; } = null!;
}
