namespace eTeren.Model.Responses;

public sealed record UserResponse(
    int Id,
    string FirstName,
    string LastName,
    string Username,
    string Email,
    IReadOnlyList<string> Roles);
