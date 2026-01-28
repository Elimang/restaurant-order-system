using RestaurantOrderApi.Models;
using RestaurantOrderApi.Dto;

namespace RestaurantOrderApi.Services;

public interface ITableService
{
    Task<IEnumerable<TableDto>> GetAllTablesAsync();
    Task<TableDto> GetTableByIdAsync(int id);
    Task<TableDto> CreateTableAsync(CreateTableDto createTableDto);
    Task<TableDto> UpdateTableAsync(int id, UpdateTableDto updateTableDto);
    Task<bool> DeleteTableAsync(int id);
}
