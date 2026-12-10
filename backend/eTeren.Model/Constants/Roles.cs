namespace eTeren.Model.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Researcher = "Researcher";
    public const string User = "User";

    public static readonly IReadOnlyList<string> All = [Admin, Researcher, User];
}
