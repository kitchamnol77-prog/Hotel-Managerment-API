using HotelApi.DTOs;
using HotelApi.Exceptions;
using HotelApi.Models;
using HotelApi.Repositories;

namespace HotelApi.Services;

public class RoomService : IRoomService
{
    private static readonly string[] RoomTypes = { "Single", "Double", "Twin", "Suite" };
    private static readonly string[] Statuses = { "Available", "Occupied", "Cleaning", "Maintenance" };

    private readonly IRoomRepository _roomRepository;
    private readonly ILogger<RoomService> _logger;

    public RoomService(IRoomRepository roomRepository, ILogger<RoomService> logger)
    {
        _roomRepository = roomRepository;
        _logger = logger;
    }

    public Task<List<Room>> GetAllAsync() =>
        _roomRepository.GetAllAsync();

    public async Task<Room> GetByIdAsync(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        return room ?? throw new NotFoundException($"Room with Id {id} was not found.");
    }

    public async Task<Room> CreateAsync(CreateRoomDto dto)
    {
        var roomNumber = dto.RoomNumber?.Trim() ?? string.Empty;
        ValidateRoomFields(roomNumber, dto.RoomType, dto.Floor, dto.PricePerNight, dto.MaxGuests);

        if (await _roomRepository.RoomNumberExistsAsync(roomNumber))
            throw new BadRequestException($"Room number {roomNumber} already exists.");

        var room = new Room
        {
            RoomNumber = roomNumber,
            RoomType = dto.RoomType,
            Floor = dto.Floor,
            PricePerNight = dto.PricePerNight,
            MaxGuests = dto.MaxGuests,
            Status = "Available",
            CreatedAt = DateTime.UtcNow
        };

        var created = await _roomRepository.AddAsync(room);
        _logger.LogInformation("Created room {RoomNumber} (Id {RoomId})", created.RoomNumber, created.Id);
        return created;
    }

    public async Task<Room> UpdateAsync(int id, UpdateRoomDto dto)
    {
        var room = await GetByIdAsync(id);
        var roomNumber = dto.RoomNumber?.Trim() ?? string.Empty;
        ValidateRoomFields(roomNumber, dto.RoomType, dto.Floor, dto.PricePerNight, dto.MaxGuests);

        if (await _roomRepository.RoomNumberExistsAsync(roomNumber, id))
            throw new BadRequestException($"Room number {roomNumber} already exists.");

        room.RoomNumber = roomNumber;
        room.RoomType = dto.RoomType;
        room.Floor = dto.Floor;
        room.PricePerNight = dto.PricePerNight;
        room.MaxGuests = dto.MaxGuests;

        await _roomRepository.UpdateAsync(room);
        _logger.LogInformation("Updated room {RoomId}", id);
        return room;
    }

    public async Task DeleteAsync(int id)
    {
        var room = await GetByIdAsync(id);

        if (room.Status == "Occupied")
            throw new BadRequestException("Room is occupied");

        await _roomRepository.DeleteAsync(room);
        _logger.LogInformation("Deleted room {RoomId}", id);
    }

    public async Task<List<Room>> GetAvailableAsync(int guests)
    {
        if (guests < 1 || guests > 6)
            throw new BadRequestException("Query parameter 'guests' must be between 1 and 6.");

        return await _roomRepository.GetAvailableAsync(guests);
    }

    public async Task<List<Room>> GetByTypeAsync(string roomType)
    {
        if (!RoomTypes.Contains(roomType))
            throw new BadRequestException($"RoomType must be one of: {string.Join(", ", RoomTypes)}.");

        return await _roomRepository.GetByTypeAsync(roomType);
    }

    public async Task<Room> ChangeStatusAsync(int id, string status)
    {
        var room = await GetByIdAsync(id);

        if (!Statuses.Contains(status))
            throw new BadRequestException($"Status must be one of: {string.Join(", ", Statuses)}.");

        // Business rule: an Occupied room can only move to Cleaning (not directly to Available).
        if (room.Status == "Occupied" && status is not ("Occupied" or "Cleaning"))
        {
            throw new BadRequestException(status == "Available"
                ? "An occupied room must go to Cleaning before it becomes Available."
                : "An occupied room can only be changed to Cleaning.");
        }

        room.Status = status;
        await _roomRepository.UpdateAsync(room);
        _logger.LogInformation("Room {RoomId} status changed to {Status}", id, status);
        return room;
    }

    public async Task<Dictionary<string, int>> GetStatusSummaryAsync() =>
        await _roomRepository.GetStatusCountsAsync();

    private static void ValidateRoomFields(string roomNumber, string roomType, int floor,
        decimal pricePerNight, int maxGuests)
    {
        EnsureRequired(roomNumber, 10, "RoomNumber");

        if (!RoomTypes.Contains(roomType))
            throw new BadRequestException($"RoomType must be one of: {string.Join(", ", RoomTypes)}.");

        if (floor < 1 || floor > 10)
            throw new BadRequestException("Floor must be between 1 and 10.");

        if (pricePerNight <= 0)
            throw new BadRequestException("PricePerNight must be greater than 0.");

        if (maxGuests < 1 || maxGuests > 6)
            throw new BadRequestException("MaxGuests must be between 1 and 6.");
    }

    private static void EnsureRequired(string value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
            throw new BadRequestException($"{fieldName} is required and must be at most {maxLength} characters.");
    }
}
