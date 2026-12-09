using HotelApi.DTOs;
using HotelApi.Models;

namespace HotelApi.Services;

public interface IRoomService
{
    Task<List<Room>> GetAllAsync();
    Task<Room> GetByIdAsync(int id);
    Task<Room> CreateAsync(CreateRoomDto dto);
    Task<Room> UpdateAsync(int id, UpdateRoomDto dto);
    Task DeleteAsync(int id);
    Task<List<Room>> GetAvailableAsync(int guests);
    Task<List<Room>> GetByTypeAsync(string roomType);
    Task<Room> ChangeStatusAsync(int id, string status);
    Task<Dictionary<string, int>> GetStatusSummaryAsync();
}
