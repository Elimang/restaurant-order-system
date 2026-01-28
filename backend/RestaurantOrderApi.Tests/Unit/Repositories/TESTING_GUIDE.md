# Repository Testing Guide

## How to Write Repository Tests

### Pattern for Each Test:

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedResult()
{
    // ARRANGE - Insert test data into database
    var testData = new Table { /* ... */ };
    _context.Tables.Add(testData);
    await _context.SaveChangesAsync();
    
    // ACT - Call repository method
    var result = await _repository.GetByIdAsync(testData.Id);
    
    // ASSERT - Verify result
    result.Should().NotBeNull();
    result.DisplayNumber.Should().Be(expected);
    
    // ASSERT - Optionally verify database state
    var fromDb = await _context.Tables.FindAsync(testData.Id);
    fromDb.Should().NotBeNull();
}
```

---

## Tests to Write for TableRepository:

### 1. GetByIdAsync Tests

**Test 1: GetByIdAsync_WithExistingTable_ReturnsTable**
```csharp
// Arrange: Create and save a table
// Act: Call GetByIdAsync with that table's ID
// Assert: Returns the correct table with all properties
```

**Test 2: GetByIdAsync_WithNonExistingId_ReturnsNull**
```csharp
// Arrange: Empty database (or use random ID like 999)
// Act: Call GetByIdAsync(999)
// Assert: Returns null
```

---

### 2. GetAllAsync Tests

**Test 3: GetAllAsync_WithNoTables_ReturnsEmptyList**
```csharp
// Arrange: Empty database
// Act: Call GetAllAsync()
// Assert: Returns empty list (not null!)
```

**Test 4: GetAllAsync_WithMultipleTables_ReturnsAllTables**
```csharp
// Arrange: Insert 3 tables
// Act: Call GetAllAsync()
// Assert: Returns list with 3 items
// Assert: All tables are present
```

---

### 3. AddAsync Tests

**Test 5: AddAsync_CreatesTableInDatabase**
```csharp
// Arrange: Create table object (not saved yet)
// Act: Call AddAsync(table)
// Assert: table.Id > 0 (database assigned ID)
// Assert: Can find table in database using FindAsync
```

**Test 6: AddAsync_SetsCreatedAtAndUpdatedAt**
```csharp
// Arrange: Create table
// Act: Call AddAsync(table)
// Assert: CreatedAt is set
// Assert: UpdatedAt is set
// Note: Your service sets these, so this might not be needed
```

---

### 4. UpdateAsync Tests

**Test 7: UpdateAsync_ModifiesExistingTable**
```csharp
// Arrange: Create and save a table
// Arrange: Detach entity (_context.ChangeTracker.Clear())
// Arrange: Modify the table's DisplayNumber
// Act: Call UpdateAsync(table)
// Assert: Returns updated table
// Assert: Database contains updated values
```

**Test 8: UpdateAsync_UpdatesAllFields**
```csharp
// Arrange: Create table with DisplayNumber=5, AccessCode="OLD"
// Arrange: Change to DisplayNumber=10, AccessCode="NEW"
// Act: Call UpdateAsync(table)
// Assert: All fields updated in database
```

---

### 5. DeleteAsync Tests

**Test 9: DeleteAsync_RemovesTableFromDatabase**
```csharp
// Arrange: Create and save table
// Act: Call DeleteAsync(table)
// Assert: FindAsync returns null (table deleted)
```

**Test 10: DeleteAsync_CanDeleteMultipleTimes**
```csharp
// Arrange: Create and save 2 tables
// Act: Delete both
// Assert: Both deleted from database
```

---

## Important Patterns:

### Detaching Entities (for Update tests)
```csharp
// After SaveChangesAsync, EF tracks the entity
_context.ChangeTracker.Clear(); // Detach all entities
// Now you can modify and update without tracking conflicts
```

### Checking Database State
```csharp
// Don't just trust the return value - verify database!
var fromDb = await _context.Tables.FindAsync(id);
fromDb.Should().NotBeNull();
fromDb.DisplayNumber.Should().Be(expected);
```

### Creating Test Data
```csharp
var table = new Table
{
    DisplayNumber = 5,
    AccessCode = "TABLE5",
    CreatedAt = DateTime.UtcNow,
    UpdatedAt = DateTime.UtcNow
    // Don't set Id - database assigns it
};
```

---

## Common Mistakes to Avoid:

❌ **Not detaching entities before update**
```csharp
// BAD - EF still tracking first version
var table = new Table { /* ... */ };
_context.Tables.Add(table);
await _context.SaveChangesAsync();
table.DisplayNumber = 10;
await _repository.UpdateAsync(table); // Might not work as expected!
```

✅ **Detach first**
```csharp
// GOOD
_context.ChangeTracker.Clear(); // Detach
table.DisplayNumber = 10;
await _repository.UpdateAsync(table); // Works correctly
```

❌ **Not verifying database state**
```csharp
// BAD - only checks return value
var result = await _repository.AddAsync(table);
result.Should().NotBeNull(); // What if nothing was saved?
```

✅ **Verify in database**
```csharp
// GOOD
var result = await _repository.AddAsync(table);
var fromDb = await _context.Tables.FindAsync(result.Id);
fromDb.Should().NotBeNull(); // Actually saved!
```

---

## Example Complete Test:

```csharp
[Fact]
public async Task UpdateAsync_ModifiesExistingTable()
{
    // Arrange - Create and save table
    var table = new Table
    {
        DisplayNumber = 5,
        AccessCode = "TABLE5",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    _context.Tables.Add(table);
    await _context.SaveChangesAsync();
    
    // Arrange - Detach and modify
    _context.ChangeTracker.Clear();
    table.DisplayNumber = 15;
    table.AccessCode = "TABLE15";
    
    // Act
    var result = await _repository.UpdateAsync(table);
    
    // Assert - Check return value
    result.DisplayNumber.Should().Be(15);
    result.AccessCode.Should().Be("TABLE15");
    
    // Assert - Verify database state
    var fromDb = await _context.Tables.FindAsync(table.Id);
    fromDb!.DisplayNumber.Should().Be(15);
    fromDb.AccessCode.Should().Be("TABLE15");
}
```

---

## Run Your Tests:

```bash
# Run all tests
dotnet test

# Run only repository tests
dotnet test --filter "FullyQualifiedName~Repositories"

# Run only one test
dotnet test --filter "FullyQualifiedName~GetByIdAsync_WithExistingTable"
```
