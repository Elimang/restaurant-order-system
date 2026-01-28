using RestaurantOrderApi.Models;

namespace RestaurantOrderApi.Repositories;

public interface ITableRepository
{
    Task<IEnumerable<Table>> GetAllAsync();
    Task<Table?> GetByIdAsync(int id);
    Task<Table> AddAsync(Table table);
    Task<Table> UpdateAsync(Table table);
    Task DeleteAsync(Table table);
    Task<bool> ExistsByDisplayNumberAsync(int displayNumber);
    Task<bool> ExistsByAccessCodeAsync(string accessCode);
}