namespace eTeren.Database.Entities;

public class MlModelClass
{
    public int Id { get; set; }
    public int MlModelId { get; set; }
    public MlModel MlModel { get; set; } = null!;
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
    public int TestImageCount { get; set; }
    public double Accuracy { get; set; }
    public int? MostConfusedWithSpeciesId { get; set; }
    public Species? MostConfusedWithSpecies { get; set; }
}
