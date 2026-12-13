namespace eTeren.Model.Responses;

public sealed record AuthResponse(string AccessToken, string RefreshToken, UserResponse User);
