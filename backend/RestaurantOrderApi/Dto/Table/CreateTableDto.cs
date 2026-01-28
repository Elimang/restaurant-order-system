namespace RestaurantOrderApi.Dto;

public class CreateTableDto
{
    public required int DisplayNumber { get; set; }
    public required string AccessCode { get; set; }
    public string? QrCodeUrl { get; set; }
}