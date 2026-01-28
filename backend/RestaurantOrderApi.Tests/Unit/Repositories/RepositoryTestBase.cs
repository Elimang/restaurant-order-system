using Microsoft.EntityFrameworkCore;
using RestaurantOrderApi.Models;
using RestaurantOrderApi.Repositories;

namespace RestaurantOrderApi.Tests.Unit.Repositories;

/// <summary>
/// Base class for repository tests that need a database context.
/// Handles setup and teardown of in-memory database.
/// 
/// Usage:
///   public class TableRepositoryTests : RepositoryTestBase
///   {
///       [Fact]
///       public async Task MyTest()
///       {
///           // Use: _context, _repository (already initialized)
///       }
///   }
/// </summary>
public abstract class RepositoryTestBase : IDisposable
{
    protected readonly RestaurantDbContext _context;

    protected RepositoryTestBase()
    {
        // Create fresh in-memory database for each test
        var options = new DbContextOptionsBuilder<RestaurantDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new RestaurantDbContext(options);
    }

    /// <summary>
    /// Clean up database after test completes
    /// </summary>
    public void Dispose()
    {
        _context.Database.EnsureDeleted(); // Delete in-memory database
        _context.Dispose();
    }
}
