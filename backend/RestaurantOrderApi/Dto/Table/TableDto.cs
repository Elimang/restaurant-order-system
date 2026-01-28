namespace RestaurantOrderApi.Dto;

public class TableDto
{
    public int Id { get; set; }
    public int DisplayNumber { get; set; }
    public string AccessCode { get; set; } = null!;
    public string? QrCodeUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}