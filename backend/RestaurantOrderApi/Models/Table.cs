using RestaurantOrderApi.Enums;

namespace RestaurantOrderApi.Models;

public class Table
{
    public int Id { get; set; }
    public required int DisplayNumber { get; set; }
    public required string AccessCode { get; set; }
    public string? QrCodeUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}