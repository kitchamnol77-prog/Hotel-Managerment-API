using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApi.Models;

public class Room
{
    public int Id { get; set; }

    [Required, MaxLength(10)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string RoomType { get; set; } = string.Empty;

    public int Floor { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PricePerNight { get; set; }

    public int MaxGuests { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Available";

    [Column(TypeName = "datetime2")]
    public DateTime CreatedAt { get; set; }
}
