using HotelApi.Models;

namespace HotelApi.Repositories;

public interface IHotelServiceRepository
{
    Task<List<HotelService>> GetAllAsync();
    Task<HotelService?> GetByIdAsync(int id);
    Task<List<HotelService>> GetByCategoryAsync(string category);
    Task<List<HotelService>> GetActiveSortedByPriceAsync();
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<HotelService> AddAsync(HotelService hotelService);
    Task UpdateAsync(HotelService hotelService);
    Task DeleteAsync(HotelService hotelService);
}
