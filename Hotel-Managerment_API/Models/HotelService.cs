using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApi.Models;

public class HotelService
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Category { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public int? DurationMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(300)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime CreatedAt { get; set; }
}
