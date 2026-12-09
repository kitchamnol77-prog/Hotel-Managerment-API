namespace HotelApi.DTOs;

public class UpdateRoomDto
{
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public int Floor { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
}
