using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class FieldTripRegistration
{
    public int Id { get; set; }
    public int FieldTripId { get; set; }
    public FieldTrip FieldTrip { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string? Note { get; set; }
    public RegistrationStatus Status { get; set; }
    public int? DecidedById { get; set; }
    public User? DecidedBy { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? RejectionReason { get; set; }
    public int? CancelledById { get; set; }
    public User? CancelledBy { get; set; }
    public DateTime? CancelledAt { get; set; }
    public bool? Attended { get; set; }
    public DateTime CreatedAt { get; set; }
}
