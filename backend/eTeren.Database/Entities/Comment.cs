namespace eTeren.Database.Entities;

public class Comment
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
    public bool IsHidden { get; set; }
    public int? HiddenById { get; set; }
    public User? HiddenBy { get; set; }
    public DateTime? HiddenAt { get; set; }
    public string? HiddenReason { get; set; }
    public DateTime CreatedAt { get; set; }
}
