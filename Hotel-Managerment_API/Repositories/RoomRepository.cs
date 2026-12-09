using HotelApi.Data;
using HotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _context;

    public RoomRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Room>> GetAllAsync() =>
        await _context.Rooms.OrderBy(r => r.Id).ToListAsync();

    public async Task<Room?> GetByIdAsync(int id) =>
        await _context.Rooms.FindAsync(id);

    public async Task<List<Room>> GetAvailableAsync(int guests) =>
        await _context.Rooms
            .Where(r => r.Status == "Available" && r.MaxGuests >= guests)
            .OrderBy(r => r.Id)
            .ToListAsync();

    public async Task<List<Room>> GetByTypeAsync(string roomType) =>
        await _context.Rooms
            .Where(r => r.RoomType == roomType)
            .OrderBy(r => r.Id)
            .ToListAsync();

    public async Task<Dictionary<string, int>> GetStatusCountsAsync()
    {
        var counts = await _context.Rooms
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return counts.ToDictionary(c => c.Status, c => c.Count);
    }

    public async Task<bool> RoomNumberExistsAsync(string roomNumber, int? excludeId = null) =>
        await _context.Rooms.AnyAsync(r =>
            r.RoomNumber == roomNumber && (excludeId == null || r.Id != excludeId));

    public async Task<Room> AddAsync(Room room)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
        return room;
    }

    public async Task UpdateAsync(Room room)
    {
        _context.Rooms.Update(room);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Room room)
    {
        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
    }
}
