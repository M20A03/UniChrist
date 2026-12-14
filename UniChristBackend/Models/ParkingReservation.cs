using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UniChristBackend.Models;

[Table("phase3_parking_reservations")]
public sealed class ParkingReservation
{
    public long Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public int SlotId { get; set; }
    public ParkingSlot? Slot { get; set; }
    [Required, MaxLength(30)] public string VehicleRegistration { get; set; } = "";
    public DateTime StartUtc { get; set; }
    // Unique indexes enforce exactly one active reservation per slot, student and vehicle per hour.
    // NULL permits retained cancelled history without blocking rebooking.
    [ConcurrencyCheck] public int? Active { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }
}
public sealed record ParkingReservationPage(DateOnly Day,int Hour,IReadOnlyList<ParkingSlot> Slots,IReadOnlyList<ParkingReservation> Mine,bool Staff=false);
