using HotelApi.DTOs;
using HotelApi.Exceptions;
using HotelApi.Models;
using HotelApi.Repositories;

namespace HotelApi.Services;

public class HotelServiceService : IHotelServiceService
{
    private static readonly string[] Categories = { "Transport", "Tour", "Laundry", "Spa", "Food" };

    private readonly IHotelServiceRepository _serviceRepository;
   

    public HotelServiceService(IHotelServiceRepository serviceRepository,
        ILogger<HotelServiceService> logger)
    {
        _serviceRepository = serviceRepository;
        
    }

    public Task<List<HotelService>> GetAllAsync() =>
        _serviceRepository.GetAllAsync();

    public async Task<HotelService> GetByIdAsync(int id)
    {
        var hotelService = await _serviceRepository.GetByIdAsync(id);
        return hotelService ?? throw new NotFoundException($"Hotel service with Id {id} was not found.");
    }

    public async Task<HotelService> CreateAsync(CreateHotelServiceDto dto)
    {
        var name = dto.Name?.Trim() ?? string.Empty;
        ValidateFields(name, dto.Category, dto.Price, dto.DurationMinutes, dto.Description);

        if (await _serviceRepository.NameExistsAsync(name))
            throw new BadRequestException($"A hotel service named '{name}' already exists.");

        var hotelService = new HotelService
        {
            Name = name,
            Category = dto.Category,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            IsActive = dto.IsActive,
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var created = await _serviceRepository.AddAsync(hotelService);
        return created;
    }

    public async Task<HotelService> UpdateAsync(int id, UpdateHotelServiceDto dto)
    {
        var hotelService = await GetByIdAsync(id);
        var name = dto.Name?.Trim() ?? string.Empty;
        ValidateFields(name, dto.Category, dto.Price, dto.DurationMinutes, dto.Description);

        if (await _serviceRepository.NameExistsAsync(name, id))
            throw new BadRequestException($"A hotel service named '{name}' already exists.");

        hotelService.Name = name;
        hotelService.Category = dto.Category;
        hotelService.Price = dto.Price;
        hotelService.DurationMinutes = dto.DurationMinutes;
        hotelService.IsActive = dto.IsActive;
        hotelService.Description = dto.Description?.Trim();

        await _serviceRepository.UpdateAsync(hotelService);
        return hotelService;
    }

    public async Task DeleteAsync(int id)
    {
        var hotelService = await GetByIdAsync(id);
        await _serviceRepository.DeleteAsync(hotelService);
    }

    public async Task<List<HotelService>> GetByCategoryAsync(string category)
    {
        if (!Categories.Contains(category))
            throw new BadRequestException($"Category must be one of: {string.Join(", ", Categories)}.");

        return await _serviceRepository.GetByCategoryAsync(category);
    }

    public Task<List<HotelService>> GetActiveSortedByPriceAsync() =>
        _serviceRepository.GetActiveSortedByPriceAsync();

    private static void ValidateFields(string name, string category, decimal price,
        int? durationMinutes, string? description)
    {
        EnsureRequired(name, 100, "Name");

        if (!Categories.Contains(category))
            throw new BadRequestException($"Category must be one of: {string.Join(", ", Categories)}.");

        if (price < 0)
            throw new BadRequestException("Price must be 0 or greater (0 means free).");

        if (durationMinutes is <= 0)
            throw new BadRequestException("DurationMinutes must be greater than 0 when provided.");

        if (description?.Length > 300)
            throw new BadRequestException("Description must be at most 300 characters.");
    }

    private static void EnsureRequired(string value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
            throw new BadRequestException($"{fieldName} is required and must be at most {maxLength} characters.");
    }
}
