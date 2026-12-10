using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class FieldTrip
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrganizerId { get; set; }
    public User Organizer { get; set; } = null!;
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public string MeetingPointName { get; set; } = string.Empty;
    public double MeetingLatitude { get; set; }
    public double MeetingLongitude { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public int Capacity { get; set; }
    public int TripDifficultyId { get; set; }
    public TripDifficulty TripDifficulty { get; set; } = null!;
    public string? ImagePath { get; set; }
    public FieldTripStatus Status { get; set; }
    public int? CancelledById { get; set; }
    public User? CancelledBy { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<FieldTripSubcategory> Subcategories { get; set; } = [];
    public ICollection<FieldTripRegistration> Registrations { get; set; } = [];
}
