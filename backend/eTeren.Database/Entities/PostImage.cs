namespace eTeren.Database.Entities;

public class PostImage
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    public string Path { get; set; } = string.Empty;
}
