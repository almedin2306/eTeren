using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Services.Crud;

/// <summary>Recognises the SQL Server errors that mean a broken rule and not a fault of the server.</summary>
public static class SqlErrorExtensions
{
    // SQL Server error numbers: duplicate value in a unique index, and a foreign key conflict.
    private const int UniqueIndexViolation = 2601;
    private const int ForeignKeyViolation = 547;

    public static bool IsUniqueIndexViolation(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: UniqueIndexViolation };

    public static bool IsForeignKeyViolation(this DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: ForeignKeyViolation };
}
