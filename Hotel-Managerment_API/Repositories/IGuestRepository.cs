using HotelApi.Models;

namespace HotelApi.Repositories;

public interface IGuestRepository
{
    Task<List<Guest>> GetAllAsync();
    Task<Guest?> GetByIdAsync(int id);
    Task<List<Guest>> SearchByNameAsync(string name);
    Task<List<Guest>> GetByNationalityAsync(string nationality);
    Task<bool> PassportExistsAsync(string passportOrIdNo, int? excludeId = null);
    Task<Guest> AddAsync(Guest guest);
    Task UpdateAsync(Guest guest);
    Task DeleteAsync(Guest guest);
}
