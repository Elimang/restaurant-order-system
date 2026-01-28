using Microsoft.EntityFrameworkCore;
using RestaurantOrderApi.Enums;

namespace RestaurantOrderApi.Models;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
    {
    }

    public DbSet<Table> Tables => Set<Table>();
    public DbSet<TableSession> TableSessions => Set<TableSession>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Role)
                .HasConversion<string>()
                .HasDefaultValue(UserRole.Customer);
            entity.HasOne(e => e.TableSession)
                .WithMany(ts => ts.Customers)
                .HasForeignKey(e => e.TableSessionId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // Table Configuration
        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DisplayNumber).IsRequired();
            entity.Property(e => e.AccessCode).IsRequired();
            entity.Property(e => e.QrCodeUrl);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // TableSession Configuration
        modelBuilder.Entity<TableSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Table)
                .WithMany()
                .HasForeignKey(e => e.TableId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.OpenedByUser)
                .WithMany()
                .HasForeignKey(e => e.OpenedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(e => e.Status)
                .HasConversion<string>();
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);
            entity.Property(e => e.StartTime)
                .HasColumnType("timestamp with time zone");
            entity.Property(e => e.EndTime)
                .HasColumnType("timestamp with time zone");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // Product Configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10,2)");
            entity.Property(e => e.AycePrice)
                .HasColumnType("decimal(10,2)");
            entity.Property(e => e.IsAyceMenu)
                .HasDefaultValue(false);
            entity.Property(e => e.IsAvailable)
                .HasDefaultValue(true);
            entity.Property(e => e.SortOrder)
                .HasDefaultValue(0);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // Order Configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.TableSession)
                .WithMany(ts => ts.Orders)
                .HasForeignKey(e => e.TableSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.OrderedByUser)
                .WithMany()
                .HasForeignKey(e => e.OrderedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.Property(e => e.TotalPrice)
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);
            entity.Property(e => e.IsPrinted)
                .HasDefaultValue(false);
            entity.Property(e => e.OrderTime)
                .HasColumnType("timestamp with time zone");
            entity.Property(e => e.PrintedAt)
                .HasColumnType("timestamp with time zone");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // OrderItem Configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalPrice)
                .HasColumnType("decimal(10,2)");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}