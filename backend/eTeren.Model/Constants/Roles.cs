namespace eTeren.Model.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Researcher = "Researcher";
    public const string User = "User";

    // For [Authorize(Roles = ...)]: either role is enough.
    public const string AdminOrResearcher = $"{Admin},{Researcher}";

    public static readonly IReadOnlyList<string> All = [Admin, Researcher, User];
}
