namespace eTeren.Database.Entities;

public class Species : IEntity
{
    public int Id { get; set; }
    public string ScientificName { get; set; } = string.Empty;
    public string? CommonName { get; set; }
    public int GenusId { get; set; }
    public Genus Genus { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsSensitive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<SpeciesImage> Images { get; set; } = [];
}
