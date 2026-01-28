using Xunit;
using Moq;
using FluentAssertions;
using RestaurantOrderApi.Services;
using RestaurantOrderApi.Repositories;
using RestaurantOrderApi.Models;
using RestaurantOrderApi.Dto;
using RestaurantOrderApi.Exceptions;

namespace RestaurantOrderApi.Tests.Unit.Services;

public class TableServiceTests
{
    private readonly Mock<ITableRepository> _mockRepository;
    private readonly TableService _service;

    public TableServiceTests()
    {
        _mockRepository = new Mock<ITableRepository>();
        _service = new TableService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetAllTablesAsync_ReturnsListOfTableDtos()
    {
        // Arrange
        var tables = new List<Table>
        {
            new Table
            {
                Id = 1,
                DisplayNumber = 1,
                AccessCode = "TABLE1",
                QrCodeUrl = "https://example.com/qr/1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Table
            {
                Id = 2,
                DisplayNumber = 2,
                AccessCode = "TABLE2",
                QrCodeUrl = "https://example.com/qr/2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tables);

        // Act
        IEnumerable<TableDto>? result = await _service.GetAllTablesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Count().Should().Be(2);
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllTablesAsync_WhenNoTablesExist_ReturnsEmptyList()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Table>());

        // Act
        IEnumerable<TableDto>? result = await _service.GetAllTablesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTableByIdAsync_WhenTableExists_ReturnsTableDto()
    {
        // Arrange
        int tableId = 1;
        var table = new Table
        {
            Id = tableId,
            DisplayNumber = 5,
            AccessCode = "TABLE5",
            QrCodeUrl = "https://example.com/qr/5",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByIdAsync(tableId))
            .ReturnsAsync(table);

        // Act
        TableDto? result = await _service.GetTableByIdAsync(tableId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(tableId);
        result.DisplayNumber.Should().Be(5);
        result.AccessCode.Should().Be("TABLE5");
        _mockRepository.Verify(r => r.GetByIdAsync(tableId), Times.Once);
    }

    [Fact]
    public async Task GetTableByIdAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        int tableId = 999;
        _mockRepository.Setup(r => r.GetByIdAsync(tableId))
            .ReturnsAsync((Table?)null);

        // Act
        Func<Task> act = async () => await _service.GetTableByIdAsync(tableId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Table with ID {tableId} not found.");
    }

    [Fact]
    public async Task CreateTableAsync_WithValidData_CreatesAndReturnsTable()
    {
        // Arrange
        var createDto = new CreateTableDto
        {
            DisplayNumber = 10,
            AccessCode = "TABLE10",
            QrCodeUrl = null
        };

        var createdTable = new Table
        {
            Id = 1,
            DisplayNumber = 10,
            AccessCode = "TABLE10",
            QrCodeUrl = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };



        _mockRepository.Setup(r => r.ExistsByDisplayNumberAsync(It.IsAny<int>()))
            .ReturnsAsync(false);
        _mockRepository.Setup(r => r.ExistsByAccessCodeAsync(It.IsAny<string>()))
            .ReturnsAsync(false);
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Table>()))
            .ReturnsAsync(createdTable);

        // Act
        TableDto? result = await _service.CreateTableAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.DisplayNumber.Should().Be(10);
        result.AccessCode.Should().Be("TABLE10");
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Table>()), Times.Once);
    }

    [Fact]
    public async Task CreateTableAsync_WithDuplicateDisplayNumber_ThrowsConflictException()
    {
        // Arrange
        CreateTableDto createDto = new CreateTableDto
        {   
            DisplayNumber = 1,
            AccessCode = "TABLE1",
            QrCodeUrl = null
        };

        _mockRepository.Setup(r => r.ExistsByDisplayNumberAsync(1))
            .ReturnsAsync(true);
        _mockRepository.Setup(r => r.ExistsByAccessCodeAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        // Act
        Func<Task> act = async () => await _service.CreateTableAsync(createDto);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage($"Table with number {createDto.DisplayNumber} already exists.");
    }

    [Fact]
    public async Task CreateTableAsync_WithDuplicateAccessCode_ThrowsConflictException()
    {
        // Arrange
        var createDto = new CreateTableDto
        {   
            DisplayNumber = 1,
            AccessCode = "TABLE1",
            QrCodeUrl = null
        };

        _mockRepository.Setup(r => r.ExistsByDisplayNumberAsync(It.IsAny<int>()))
            .ReturnsAsync(false);
        _mockRepository.Setup(r => r.ExistsByAccessCodeAsync("TABLE1"))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _service.CreateTableAsync(createDto);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage($"Table with access code {createDto.AccessCode} already exists.");
    }

    [Fact]
    public async Task UpdateTableAsync_WithValidData_UpdatesAndReturnsTable()
    {
        // Arrange
        var existingTable = new Table
        {
            Id = 1,
            DisplayNumber = 1,
            AccessCode = "TABLE1",
            QrCodeUrl = "https://example.com/qr/1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var updateDto = new UpdateTableDto
        {
            DisplayNumber = 5,
            AccessCode = "TABLE5",
            QrCodeUrl = "https://example.com/qr/5"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingTable);
        
        // Service modifies existingTable and passes it to UpdateAsync
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Table>()))
            .ReturnsAsync((Table t) => t); // Return the same table that was passed in

        // Act
        TableDto? result = await _service.UpdateTableAsync(1, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.DisplayNumber.Should().Be(5);
        result.AccessCode.Should().Be("TABLE5");
        result.QrCodeUrl.Should().Be("https://example.com/qr/5");
        
        // Verify UpdateAsync was called once with the modified table
        _mockRepository.Verify(r => r.UpdateAsync(It.Is<Table>(t => 
            t.Id == 1 && 
            t.DisplayNumber == 5 && 
            t.AccessCode == "TABLE5")), Times.Once);
    }

    [Fact]
    public async Task UpdateTableAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        int tableId = 1;
        // Arrange
        var updateDto = new UpdateTableDto
        {
            DisplayNumber = 5
        };

        _mockRepository.Setup(r => r.GetByIdAsync(tableId))
            .ReturnsAsync((Table?)null);

        // Act
        Func<Task> act = async () => await _service.UpdateTableAsync(tableId, updateDto);
        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Table with ID {tableId} not found.");
    }

    [Fact]
    public async Task UpdateTableAsync_WithNoFields_ThrowsValidationException()
    {
        // Arrange
        var updateDto = new UpdateTableDto
        {
            DisplayNumber = null,
            AccessCode = null,
            QrCodeUrl = null
        };

        // Act
        Func<Task> act = async () => await _service.UpdateTableAsync(1, updateDto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("At least one field must be provided for update.");
    }

    [Fact]
    public async Task UpdateTableAsync_WithDuplicateDisplayNumber_ThrowsConflictException()
    {
        // Arrange
        var existingTable = new Table
        {
            Id = 1,
            DisplayNumber = 1,
            AccessCode = "TABLE1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var updateDto = new UpdateTableDto
        {
            DisplayNumber = 2
        };

        _mockRepository.Setup(r => r.GetByIdAsync(existingTable.Id))
            .ReturnsAsync(existingTable);
        _mockRepository.Setup(r => r.ExistsByDisplayNumberAsync(updateDto.DisplayNumber.Value))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _service.UpdateTableAsync(existingTable.Id, updateDto);
        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage($"Table with number {updateDto.DisplayNumber} already exists.");
    }

    [Fact]
    public async Task DeleteTableAsync_WhenTableExists_DeletesSuccessfully()
    {
        // Arrange
        int tableId = 1;
        var table = new Table
        {
            Id = tableId,
            DisplayNumber = 5,
            AccessCode = "TABLE5",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository.Setup(r => r.GetByIdAsync(tableId))
            .ReturnsAsync(table);
        _mockRepository.Setup(r => r.DeleteAsync(table))
            .Returns(Task.CompletedTask);

        // Act
        bool result = await _service.DeleteTableAsync(tableId);

        // Assert
        result.Should().BeTrue();
        _mockRepository.Verify(r => r.DeleteAsync(table), Times.Once);
    }

    [Fact]
    public async Task DeleteTableAsync_WhenTableDoesNotexist_ThrowsNotFoundException()
    {
        // Arrange
        int tableId = 999;
        _mockRepository.Setup(r => r.GetByIdAsync(tableId))
            .ReturnsAsync((Table?)null);

        // Act
        Func<Task> act = async () => await _service.DeleteTableAsync(tableId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Table with ID {tableId} not found.");
    }
}
