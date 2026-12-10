using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class SpeciesPrediction
{
    public int Id { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? ObservationId { get; set; }
    public Observation? Observation { get; set; }
    public int MlModelId { get; set; }
    public MlModel MlModel { get; set; } = null!;
    public JobStatus Status { get; set; }
    public int? AcceptedSpeciesId { get; set; }
    public Species? AcceptedSpecies { get; set; }
    public bool? MatchedVerified { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<SpeciesPredictionCandidate> Candidates { get; set; } = [];
}
