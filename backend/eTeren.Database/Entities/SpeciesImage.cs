namespace eTeren.Database.Entities;

public class SpeciesImage
{
    public int Id { get; set; }
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
    public string Path { get; set; } = string.Empty;
    public bool IsMain { get; set; }
}
