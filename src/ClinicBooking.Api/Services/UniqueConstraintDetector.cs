using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api.Services;

/// <summary>
/// Tells "someone inserted the same row a millisecond before us" apart from a real database failure.
/// Done by reflection on the provider exception so the service layer does not have to reference SqlClient or Sqlite.
/// </summary>
internal static class UniqueConstraintDetector
{
    private const int SqlServerDuplicateKey = 2601;
    private const int SqlServerDuplicateKeyConstraint = 2627;
    private const int SqliteConstraint = 19;

    public static bool IsViolation(DbUpdateException exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            var typeName = current.GetType().Name;

            if (typeName == "SqlException")
            {
                var number = current.GetType().GetProperty("Number")?.GetValue(current);
                if (number is int sqlNumber && (sqlNumber == SqlServerDuplicateKey || sqlNumber == SqlServerDuplicateKeyConstraint))
                {
                    return true;
                }
            }

            if (typeName == "SqliteException")
            {
                var code = current.GetType().GetProperty("SqliteErrorCode")?.GetValue(current);
                if (code is int sqliteCode && sqliteCode == SqliteConstraint)
                {
                    return true;
                }
            }

            if (current.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) ||
                current.Message.Contains("UNIQUE constraint failed", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
