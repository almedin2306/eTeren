namespace eTeren.Database.Entities;

public class ObservationPhoto
{
    public int Id { get; set; }
    public int ObservationId { get; set; }
    public Observation Observation { get; set; } = null!;
    public string Path { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
