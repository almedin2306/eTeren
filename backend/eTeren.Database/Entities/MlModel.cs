namespace eTeren.Database.Entities;

public class MlModel
{
    public int Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Architecture { get; set; } = string.Empty;
    public DateTime TrainedAt { get; set; }
    public int ClassCount { get; set; }
    public int TrainingImageCount { get; set; }
    public double Top1Accuracy { get; set; }
    public double Top3Accuracy { get; set; }
    public string FileName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<MlModelClass> Classes { get; set; } = [];
}
