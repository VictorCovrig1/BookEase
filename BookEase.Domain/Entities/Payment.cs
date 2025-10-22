using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookEase.BookEase.Domain.Entities;

[Table("PAYMENTS")]
public partial class Payment
{
    [Key]
    [Column("PAYMENT_ID")]
    public int PaymentId { get; set; }

    [Column("APPOINTMENT_ID")]
    public int AppointmentId { get; set; }

    [Column("AMOUNT", TypeName = "money")]
    public decimal Amount { get; set; }

    [Column("PAYMENT_STATUS")]
    public byte PaymentStatus { get; set; }

    [ForeignKey("AppointmentId")]
    [InverseProperty("Payments")]
    public virtual Appointment Appointment { get; set; } = null!;
}
