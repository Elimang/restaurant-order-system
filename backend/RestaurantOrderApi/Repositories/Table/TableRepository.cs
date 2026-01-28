using RestaurantOrderApi.Models;
using Microsoft.EntityFrameworkCore;

namespace RestaurantOrderApi.Repositories;

public class TableRepository : ITableRepository
{
    private readonly RestaurantDbContext _context;

    public TableRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Table>> GetAllAsync()
    {
        return await _context.Tables.ToListAsync();
    }

    public async Task<Table?> GetByIdAsync(int id)
    {
        return await _context.Tables.FindAsync(id);
    }

    public async Task<Table> AddAsync(Table table)
    {
        _context.Tables.Add(table);
        await _context.SaveChangesAsync();
        return table;
    }

    public async Task<Table> UpdateAsync(Table table)
    {
        _context.Tables.Update(table);
        await _context.SaveChangesAsync();
        return table;
    }

    public async Task DeleteAsync(Table table)
    {
        _context.Tables.Remove(table);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByDisplayNumberAsync(int displayNumber)
    {
        return await _context.Tables.AnyAsync(t => t.DisplayNumber == displayNumber);
    }

    public async Task<bool> ExistsByAccessCodeAsync(string accessCode)
    {
        return await _context.Tables.AnyAsync(t => t.AccessCode == accessCode);
    }
}