namespace eTeren.Database.Entities;

public class FieldTripSubcategory
{
    public int Id { get; set; }
    public int FieldTripId { get; set; }
    public FieldTrip FieldTrip { get; set; } = null!;
    public int SubcategoryId { get; set; }
    public Subcategory Subcategory { get; set; } = null!;
}
