namespace eTeren.Database.Entities;

public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
    public int? SubcategoryId { get; set; }
    public Subcategory? Subcategory { get; set; }
    public int? ObservationId { get; set; }
    public Observation? Observation { get; set; }
    public bool IsHidden { get; set; }
    public int? HiddenById { get; set; }
    public User? HiddenBy { get; set; }
    public DateTime? HiddenAt { get; set; }
    public string? HiddenReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<PostImage> Images { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
}
