using HotelApi.DTOs;
using HotelApi.Models;

namespace HotelApi.Services;

public interface IHotelServiceService
{
    Task<List<HotelService>> GetAllAsync();
    Task<HotelService> GetByIdAsync(int id);
    Task<HotelService> CreateAsync(CreateHotelServiceDto dto);
    Task<HotelService> UpdateAsync(int id, UpdateHotelServiceDto dto);
    Task DeleteAsync(int id);
    Task<List<HotelService>> GetByCategoryAsync(string category);
    Task<List<HotelService>> GetActiveSortedByPriceAsync();
}
