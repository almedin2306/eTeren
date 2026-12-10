using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class Identification
{
    public int Id { get; set; }
    public int ObservationId { get; set; }
    public Observation Observation { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
    public string? Comment { get; set; }
    public IdentificationSource Source { get; set; }
    public int? SpeciesPredictionId { get; set; }
    public SpeciesPrediction? SpeciesPrediction { get; set; }
    public DateTime CreatedAt { get; set; }
}
