namespace eTeren.Database.Entities;

public class FieldSession
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PlaceName { get; set; }
    public string? ConditionsNotes { get; set; }
    public int? FieldTripId { get; set; }
    public FieldTrip? FieldTrip { get; set; }
    public ICollection<Observation> Observations { get; set; } = [];
}
