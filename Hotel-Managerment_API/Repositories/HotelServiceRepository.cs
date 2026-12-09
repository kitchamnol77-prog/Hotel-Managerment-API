using HotelApi.Data;
using HotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Repositories;

public class HotelServiceRepository : IHotelServiceRepository
{
    private readonly AppDbContext _context;

    public HotelServiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<HotelService>> GetAllAsync() =>
        await _context.HotelServices.OrderBy(s => s.Id).ToListAsync();

    public async Task<HotelService?> GetByIdAsync(int id) =>
        await _context.HotelServices.FindAsync(id);

    public async Task<List<HotelService>> GetByCategoryAsync(string category) =>
        await _context.HotelServices
            .Where(s => s.Category == category)
            .OrderBy(s => s.Id)
            .ToListAsync();

    public async Task<List<HotelService>> GetActiveSortedByPriceAsync() =>
        await _context.HotelServices
            .Where(s => s.IsActive)
            .OrderBy(s => s.Price)
            .ToListAsync();

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        await _context.HotelServices.AnyAsync(s =>
            s.Name == name && (excludeId == null || s.Id != excludeId));

    public async Task<HotelService> AddAsync(HotelService hotelService)
    {
        _context.HotelServices.Add(hotelService);
        await _context.SaveChangesAsync();
        return hotelService;
    }

    public async Task UpdateAsync(HotelService hotelService)
    {
        _context.HotelServices.Update(hotelService);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(HotelService hotelService)
    {
        _context.HotelServices.Remove(hotelService);
        await _context.SaveChangesAsync();
    }
}
