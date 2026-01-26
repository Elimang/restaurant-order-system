using RestaurantOrderApi.Models;

namespace RestaurantOrderApi.Repositories;

public interface ITableRepository
{
    Task<IEnumerable<Table>> GetAllAsync();
    Task<Table?> GetByIdAsync(int id);
    Task<Table> AddAsync(Table table);
    Task<Table?> UpdateAsync(int id, Table table);
    Task<bool> DeleteAsync(int id);
}