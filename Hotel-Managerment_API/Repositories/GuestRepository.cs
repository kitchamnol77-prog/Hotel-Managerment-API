using HotelApi.Data;
using HotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Repositories;

public class GuestRepository : IGuestRepository
{
    private readonly AppDbContext _context;

    public GuestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Guest>> GetAllAsync() =>
        await _context.Guests.OrderBy(g => g.Id).ToListAsync();

    public async Task<Guest?> GetByIdAsync(int id) =>
        await _context.Guests.FindAsync(id);

    public async Task<List<Guest>> SearchByNameAsync(string name) =>
        await _context.Guests
            .Where(g => g.FullName.Contains(name))
            .OrderBy(g => g.Id)
            .ToListAsync();

    public async Task<List<Guest>> GetByNationalityAsync(string nationality) =>
        await _context.Guests
            .Where(g => g.Nationality == nationality)
            .OrderBy(g => g.Id)
            .ToListAsync();

    public async Task<bool> PassportExistsAsync(string passportOrIdNo, int? excludeId = null) =>
        await _context.Guests.AnyAsync(g =>
            g.PassportOrIdNo == passportOrIdNo && (excludeId == null || g.Id != excludeId));

    public async Task<Guest> AddAsync(Guest guest)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();
        return guest;
    }

    public async Task UpdateAsync(Guest guest)
    {
        _context.Guests.Update(guest);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guest guest)
    {
        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();
    }
}
