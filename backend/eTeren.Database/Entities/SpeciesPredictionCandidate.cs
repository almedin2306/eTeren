namespace eTeren.Database.Entities;

public class SpeciesPredictionCandidate
{
    public int Id { get; set; }
    public int SpeciesPredictionId { get; set; }
    public SpeciesPrediction SpeciesPrediction { get; set; } = null!;
    public int Rank { get; set; }
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
    public double Probability { get; set; }
}
