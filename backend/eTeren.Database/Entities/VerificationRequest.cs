using eTeren.Model.Enums;

namespace eTeren.Database.Entities;

public class VerificationRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int OccupationId { get; set; }
    public Occupation Occupation { get; set; } = null!;
    public string? TitleText { get; set; }
    public string ProofFilePath { get; set; } = string.Empty;
    public VerificationRequestStatus Status { get; set; }
    public int? DecidedById { get; set; }
    public User? DecidedBy { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
}
