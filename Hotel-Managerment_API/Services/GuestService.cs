using System.ComponentModel.DataAnnotations;
using HotelApi.DTOs;
using HotelApi.Exceptions;
using HotelApi.Models;
using HotelApi.Repositories;

namespace HotelApi.Services;

public class GuestService : IGuestService
{
    private readonly IGuestRepository _guestRepository;
    private readonly ILogger<GuestService> _logger;

    public GuestService(IGuestRepository guestRepository, ILogger<GuestService> logger)
    {
        _guestRepository = guestRepository;
        _logger = logger;
    }

    public Task<List<Guest>> GetAllAsync() =>
        _guestRepository.GetAllAsync();

    public async Task<Guest> GetByIdAsync(int id)
    {
        var guest = await _guestRepository.GetByIdAsync(id);
        return guest ?? throw new NotFoundException($"Guest with Id {id} was not found.");
    }

    public async Task<Guest> CreateAsync(CreateGuestDto dto)
    {
        ValidateGuestFields(dto.FullName, dto.PassportOrIdNo, dto.Nationality,
            dto.Phone, dto.Email, dto.DateOfBirth);

        var passport = dto.PassportOrIdNo.Trim();
        if (await _guestRepository.PassportExistsAsync(passport))
            throw new BadRequestException("A guest with this passport or ID number already exists.");

        var guest = new Guest
        {
            FullName = dto.FullName.Trim(),
            PassportOrIdNo = passport,
            Nationality = dto.Nationality.Trim(),
            Phone = dto.Phone.Trim(),
            Email = NormalizeEmail(dto.Email),
            DateOfBirth = dto.DateOfBirth,
            IsVip = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _guestRepository.AddAsync(guest);
        _logger.LogInformation("Created guest {GuestName} (Id {GuestId})", created.FullName, created.Id);
        return created;
    }

    public async Task<Guest> UpdateAsync(int id, UpdateGuestDto dto)
    {
        var guest = await GetByIdAsync(id);

        ValidateGuestFields(dto.FullName, dto.PassportOrIdNo, dto.Nationality,
            dto.Phone, dto.Email, dto.DateOfBirth);

        var passport = dto.PassportOrIdNo.Trim();
        if (await _guestRepository.PassportExistsAsync(passport, id))
            throw new BadRequestException("A guest with this passport or ID number already exists.");

        guest.FullName = dto.FullName.Trim();
        guest.PassportOrIdNo = passport;
        guest.Nationality = dto.Nationality.Trim();
        guest.Phone = dto.Phone.Trim();
        guest.Email = NormalizeEmail(dto.Email);
        guest.DateOfBirth = dto.DateOfBirth;

        await _guestRepository.UpdateAsync(guest);
        _logger.LogInformation("Updated guest {GuestId}", id);
        return guest;
    }

    public async Task DeleteAsync(int id)
    {
        var guest = await GetByIdAsync(id);
        await _guestRepository.DeleteAsync(guest);
        _logger.LogInformation("Deleted guest {GuestId}", id);
    }

    public async Task<List<Guest>> SearchByNameAsync(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Search name is required.");

        return await _guestRepository.SearchByNameAsync(name.Trim());
    }

    public Task<List<Guest>> GetByNationalityAsync(string nationality) =>
        _guestRepository.GetByNationalityAsync(nationality.Trim());

    public async Task<Guest> MarkAsVipAsync(int id)
    {
        var guest = await GetByIdAsync(id);

        if (!guest.IsVip)
        {
            guest.IsVip = true;
            await _guestRepository.UpdateAsync(guest);
            _logger.LogInformation("Guest {GuestId} marked as VIP", id);
        }

        return guest;
    }

    private static string? NormalizeEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim();

    private static void ValidateGuestFields(string fullName, string passport, string nationality,
        string phone, string? email, DateOnly dateOfBirth)
    {
        EnsureRequired(fullName, 150, "FullName");
        EnsureRequired(passport, 30, "PassportOrIdNo");
        EnsureRequired(nationality, 60, "Nationality");
        EnsureRequired(phone, 20, "Phone");

        if (!string.IsNullOrWhiteSpace(email) &&
            (email.Length > 150 || !new EmailAddressAttribute().IsValid(email)))
            throw new BadRequestException("Email must be a valid email address.");

        if (dateOfBirth == default)
            throw new BadRequestException("DateOfBirth is required.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dateOfBirth > today.AddYears(-18))
            throw new BadRequestException("Guest must be at least 18 years old.");
    }

    private static void EnsureRequired(string value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
            throw new BadRequestException($"{fieldName} is required and must be at most {maxLength} characters.");
    }
}
