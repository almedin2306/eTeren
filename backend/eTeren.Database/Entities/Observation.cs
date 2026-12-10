using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class Observation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? SpeciesId { get; set; }
    public Species? Species { get; set; }
    public int SubcategoryId { get; set; }
    public Subcategory Subcategory { get; set; } = null!;
    public DateTime ObservedAt { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AccuracyMeters { get; set; }
    public int? CityId { get; set; }
    public City? City { get; set; }
    public int Count { get; set; }
    public int? SexId { get; set; }
    public Sex? Sex { get; set; }
    public int? LifeStageId { get; set; }
    public LifeStage? LifeStage { get; set; }
    public int? ObservationMethodId { get; set; }
    public ObservationMethod? ObservationMethod { get; set; }
    public int? HabitatId { get; set; }
    public Habitat? Habitat { get; set; }
    public string? Notes { get; set; }
    public bool IsPublic { get; set; }
    public bool HideExactLocation { get; set; }
    public int? FieldSessionId { get; set; }
    public FieldSession? FieldSession { get; set; }
    public ObservationStatus Status { get; set; }
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<ObservationPhoto> Photos { get; set; } = [];
    public ICollection<Identification> Identifications { get; set; } = [];
}
