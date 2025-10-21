using Microsoft.EntityFrameworkCore;
using NhatDung.BusinessObject;

namespace NhatDung.DataAccess.Dao;

/// <summary>
/// Builds <see cref="FUNewsManagementContext"/> instances on demand based on the configured connection string.
/// This keeps raw database access inside the data access layer.
/// </summary>
public static class DbContextFactory
{
    private static string? _connectionString;

    public static void Configure(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public static FUNewsManagementContext CreateContext()
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException("DbContextFactory is not configured. Call Configure() with a valid connection string before using DAO classes.");
        }

        var options = new DbContextOptionsBuilder<FUNewsManagementContext>()
            .UseSqlServer(_connectionString)
            .Options;

        return new FUNewsManagementContext(options);
    }
}
