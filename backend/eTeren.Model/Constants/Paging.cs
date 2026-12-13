namespace eTeren.Model.Constants;

public static class Paging
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    // Keeps (page - 1) * pageSize far below the limit of int.
    public const int MaxPage = 1_000_000;
}
