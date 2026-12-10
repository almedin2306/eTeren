using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class ExportJob
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string FilterJson { get; set; } = string.Empty;
    public JobStatus Status { get; set; }
    public string? FilePath { get; set; }
    public DateTime? FinishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
