namespace eTeren.Database.Entities;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? ProfileImagePath { get; set; }
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public int? OccupationId { get; set; }
    public Occupation? Occupation { get; set; }
    public string? Title { get; set; }
    public bool IsVerifiedResearcher { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];
}
