using Microsoft.EntityFrameworkCore;
using RestaurantOrderApi.Models;

namespace RestaurantOrderApi.Tests.Helpers;

/// <summary>
/// Factory for creating test database contexts with in-memory database.
/// Each test gets a fresh database to ensure isolation.
/// </summary>
public static class TestDbContextFactory
{
    /// <summary>
    /// Creates a new DbContext with in-memory database.
    /// Each call creates a unique database to avoid test interference.
    /// </summary>
    public static RestaurantDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<RestaurantDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB per test
            .Options;

        return new RestaurantDbContext(options);
    }

    /// <summary>
    /// Creates a DbContext with a named database (shared across tests if needed).
    /// Use with caution - can cause test interdependencies.
    /// </summary>
    public static RestaurantDbContext CreateInMemoryDbContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<RestaurantDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;

        return new RestaurantDbContext(options);
    }
}
