namespace eTeren.Database.Security;

// The single password hash format of the application (BCrypt), used by the seeder and by authentication.
public static class PasswordHasher
{
    public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public static bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
