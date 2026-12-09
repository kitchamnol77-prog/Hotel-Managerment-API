namespace HotelApi.DTOs;

public class CreateGuestDto
{
    public string FullName { get; set; } = string.Empty;
    public string PassportOrIdNo { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
}
