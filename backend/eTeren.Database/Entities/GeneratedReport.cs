using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class GeneratedReport
{
    public int Id { get; set; }
    public ReportType Type { get; set; }
    public string ParametersJson { get; set; } = string.Empty;
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
    public string FilePath { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
