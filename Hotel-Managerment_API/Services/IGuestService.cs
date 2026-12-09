using HotelApi.DTOs;
using HotelApi.Models;

namespace HotelApi.Services;

public interface IGuestService
{
    Task<List<Guest>> GetAllAsync();
    Task<Guest> GetByIdAsync(int id);
    Task<Guest> CreateAsync(CreateGuestDto dto);
    Task<Guest> UpdateAsync(int id, UpdateGuestDto dto);
    Task DeleteAsync(int id);
    Task<List<Guest>> SearchByNameAsync(string? name);
    Task<List<Guest>> GetByNationalityAsync(string nationality);
    Task<Guest> MarkAsVipAsync(int id);
}
