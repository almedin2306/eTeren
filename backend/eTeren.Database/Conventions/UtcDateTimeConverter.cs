using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace eTeren.Database.Conventions;

// Dates are stored as UTC: a local time is converted before writing. SQL Server does not store the kind,
// so values read back are marked as UTC again.
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
