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

    public async Task<Table?> UpdateAsync(int id, Table table)
    {
        Table? existingTable = await _context.Tables.FindAsync(id);
        if (existingTable == null)
        {
            return null;
        }

        existingTable.DisplayNumber = table.DisplayNumber;
        existingTable.AccessCode = table.AccessCode;
        existingTable.QrCodeUrl = table.QrCodeUrl;
        existingTable.Status = table.Status;

        await _context.SaveChangesAsync();
        return existingTable;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Table? table = await _context.Tables.FindAsync(id);
        if (table == null)
        {
            return false;
        }

        _context.Tables.Remove(table);
        await _context.SaveChangesAsync();
        return true;
    }
}