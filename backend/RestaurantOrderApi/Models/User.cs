using RestaurantOrderApi.Enums;

namespace RestaurantOrderApi.Models;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public UserRole Role { get; set; }
    public int? TableSessionId { get; set; }
    public TableSession? TableSession { get; set; }
    public DateTime CreatedAt { get; set; }
}