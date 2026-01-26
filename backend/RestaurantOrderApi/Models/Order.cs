namespace RestaurantOrderApi.Models;

public class Order
{
    public int Id { get; set; }
    public int TableSessionId { get; set; }
    public TableSession? TableSession { get; set; }
    public int? OrderedByUserId { get; set; }
    public User? OrderedByUser { get; set; }
    public DateTime OrderTime { get; set; }
    public decimal TotalPrice { get; set; }
    public string? Notes { get; set; }
    public bool IsPrinted { get; set; }
    public DateTime? PrintedAt { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public DateTime CreatedAt { get; set; }
}