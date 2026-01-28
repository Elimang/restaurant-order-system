using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderApi.Dto;

public class UpdateTableDto
{
    [Range(1, 999, ErrorMessage = "Table number must be between 1 and 999")]
    public int? DisplayNumber { get; set; }
    
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Access code must be between 3 and 50 characters")]
    public string? AccessCode { get; set; }
    
    [Url(ErrorMessage = "QR code URL must be a valid URL")]
    public string? QrCodeUrl { get; set; }
}