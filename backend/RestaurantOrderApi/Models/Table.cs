using RestaurantOrderApi.Enums;

namespace RestaurantOrderApi.Models;

public class Table
{
    public int Id { get; set; }
    public required string DisplayNumber { get; set; }
    public required string AccessCode { get; set; }
    public string? QrCodeUrl { get; set; }
    public SessionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}