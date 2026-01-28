using RestaurantOrderApi.Models;
using RestaurantOrderApi.Dto;
using RestaurantOrderApi.Repositories;
using RestaurantOrderApi.Exceptions;

namespace RestaurantOrderApi.Services;

public class TableService : ITableService
{
    public readonly ITableRepository _tableRepository;

    public TableService(ITableRepository tableRepository)
    {
        _tableRepository = tableRepository;
    }

    public async Task<IEnumerable<TableDto>> GetAllTablesAsync()
    {
        IEnumerable<Table>? tables = await _tableRepository.GetAllAsync();
        return tables.Select(t => new TableDto
        {
            Id = t.Id,
            DisplayNumber = t.DisplayNumber,
            AccessCode = t.AccessCode,
            QrCodeUrl = t.QrCodeUrl,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        });
    }

    public async Task<TableDto> GetTableByIdAsync(int id)
    {
        Table? table = await _tableRepository.GetByIdAsync(id);
        if (table == null)
        {
            throw new NotFoundException($"Table with ID {id} not found.");
        }

        return new TableDto
        {
            Id = table.Id,
            DisplayNumber = table.DisplayNumber,
            AccessCode = table.AccessCode,
            QrCodeUrl = table.QrCodeUrl,
            CreatedAt = table.CreatedAt,
            UpdatedAt = table.UpdatedAt
        };
    }

    public async Task<TableDto> CreateTableAsync(CreateTableDto createTableDto)
    {
        if (await _tableRepository.ExistsByDisplayNumberAsync(createTableDto.DisplayNumber))
        {
            throw new ConflictException($"Table with number {createTableDto.DisplayNumber} already exists.");
        }

        if (await _tableRepository.ExistsByAccessCodeAsync(createTableDto.AccessCode))
        {
            throw new ConflictException($"Table with access code {createTableDto.AccessCode} already exists.");
        }

        var table = new Table
        {
            DisplayNumber = createTableDto.DisplayNumber,
            AccessCode = createTableDto.AccessCode,
            QrCodeUrl = createTableDto.QrCodeUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        Table createdTable = await _tableRepository.AddAsync(table);

        return new TableDto
        {
            Id = createdTable.Id,
            DisplayNumber = createdTable.DisplayNumber,
            AccessCode = createdTable.AccessCode,
            QrCodeUrl = createdTable.QrCodeUrl,
            CreatedAt = createdTable.CreatedAt,
            UpdatedAt = createdTable.UpdatedAt
        };
    }

    public async Task<TableDto> UpdateTableAsync(int id, UpdateTableDto updateTableDto)
    {
        // Validate at least one field is provided
        if (!updateTableDto.DisplayNumber.HasValue && 
            updateTableDto.AccessCode == null && 
            updateTableDto.QrCodeUrl == null)
        {
            throw new ValidationException("At least one field must be provided for update.");
        }

        // Fetch existing table
        Table? existingTable = await _tableRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Table with ID {id} not found.");

        if (updateTableDto.DisplayNumber.HasValue && 
        updateTableDto.DisplayNumber.Value != existingTable.DisplayNumber)
        {
            if (await _tableRepository.ExistsByDisplayNumberAsync(updateTableDto.DisplayNumber.Value))
            {
                throw new ConflictException($"Table with number {updateTableDto.DisplayNumber.Value} already exists.");
            }
        }

        if (updateTableDto.AccessCode != null && 
        updateTableDto.AccessCode != existingTable.AccessCode)
        {
            if (await _tableRepository.ExistsByAccessCodeAsync(updateTableDto.AccessCode))
            {
                throw new ConflictException($"Table with access code {updateTableDto.AccessCode} already exists.");
            }
        }

        // Update only provided fields
        if (updateTableDto.DisplayNumber.HasValue)
        {
            existingTable.DisplayNumber = updateTableDto.DisplayNumber.Value;
        }

        if (updateTableDto.AccessCode != null)
        {
            existingTable.AccessCode = updateTableDto.AccessCode;
        }

        if (updateTableDto.QrCodeUrl != null)
        {
            existingTable.QrCodeUrl = updateTableDto.QrCodeUrl;
        }

        existingTable.UpdatedAt = DateTime.UtcNow;

        // Save updated entity
        Table? updatedTable = await _tableRepository.UpdateAsync(existingTable);

        return new TableDto
        {
            Id = updatedTable.Id,
            DisplayNumber = updatedTable.DisplayNumber,
            AccessCode = updatedTable.AccessCode,
            QrCodeUrl = updatedTable.QrCodeUrl,
            CreatedAt = updatedTable.CreatedAt,
            UpdatedAt = updatedTable.UpdatedAt
        };
    }

    public async Task<bool> DeleteTableAsync(int id)
    {
        Table? table = await _tableRepository.GetByIdAsync(id);
        if (table == null)
        {
            throw new NotFoundException($"Table with ID {id} not found.");
        }
        
        await _tableRepository.DeleteAsync(table);
        return true;
    }
}
