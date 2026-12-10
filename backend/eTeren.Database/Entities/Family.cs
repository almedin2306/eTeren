namespace eTeren.Database.Entities;

public class Family
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SubcategoryId { get; set; }
    public Subcategory Subcategory { get; set; } = null!;
}
