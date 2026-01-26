using RestaurantOrderApi.Enums;

namespace RestaurantOrderApi.Models;

public class TableSession
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public Table? Table { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int OpenedByUserId { get; set; }
    public User? OpenedByUser { get; set; }
    public SessionStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<User> Customers { get; set; } = new List<User>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}