using HotelApi.Models;

namespace HotelApi.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<List<Room>> GetAvailableAsync(int guests);
    Task<List<Room>> GetByTypeAsync(string roomType);
    Task<Dictionary<string, int>> GetStatusCountsAsync();
    Task<bool> RoomNumberExistsAsync(string roomNumber, int? excludeId = null);
    Task<Room> AddAsync(Room room);
    Task UpdateAsync(Room room);
    Task DeleteAsync(Room room);
}
