using RestaurantOrderApi.Models;
using RestaurantOrderApi.Repositories;
using FluentAssertions;
using Xunit;

namespace RestaurantOrderApi.Tests.Unit.Repositories;

/// <summary>
/// Tests for TableRepository data access layer.
/// Uses in-memory database to test actual EF Core queries.
/// 
/// WHAT TO TEST:
/// 1. Each CRUD operation works correctly
/// 2. Queries return correct data
/// 3. Null handling
/// 4. Edge cases (empty database, multiple records)
/// 
/// HOW TO WRITE TESTS:
/// 1. Arrange: Insert test data into _context
/// 2. Act: Call repository method
/// 3. Assert: Verify result AND check database state
/// </summary>
public class TableRepositoryTests : RepositoryTestBase
{
    private readonly ITableRepository _repository;

    public TableRepositoryTests()
    {
        // Initialize repository with test database context
        _repository = new TableRepository(_context);
    }

    // TODO: Write tests following this pattern:

    // [Fact]
    // public async Task GetByIdAsync_WithExistingTable_ReturnsTable()
    // {
    //     // Arrange - Insert test data
    //     var table = new Table { /* ... */ };
    //     _context.Tables.Add(table);
    //     await _context.SaveChangesAsync();
    //
    //     // Act - Call repository method
    //     var result = await _repository.GetByIdAsync(table.Id);
    //
    //     // Assert - Verify result
    //     result.Should().NotBeNull();
    //     result.Id.Should().Be(table.Id);
    //     result.DisplayNumber.Should().Be(expected);
    // }

    // TESTS TO WRITE:
    // ✅ GetByIdAsync_WithExistingTable_ReturnsTable
    // ✅ GetByIdAsync_WithNonExistingTable_ReturnsNull
    // ✅ GetAllAsync_WithNoTables_ReturnsEmptyList
    // ✅ GetAllAsync_WithMultipleTables_ReturnsAllTables
    // ✅ AddAsync_CreatesTableInDatabase
    // ✅ AddAsync_AssignsIdToNewTable
    // ✅ UpdateAsync_ModifiesExistingTable
    // ✅ UpdateAsync_UpdatesAllFields
    // ✅ DeleteAsync_RemovesTableFromDatabase
    // ✅ DeleteAsync_TableNoLongerExists
}
