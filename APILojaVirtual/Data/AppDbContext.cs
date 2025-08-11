using Microsoft.EntityFrameworkCore;
using APILojaVirtual.Entities;

namespace APILojaVirtual.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(e =>
            {
                e.Property(p => p.Name).IsRequired().HasMaxLength(120);
                e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.Property(o => o.CustomerName).IsRequired().HasMaxLength(120);
                e.Property(o => o.Total).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<OrderItem>(e =>
            {
                e.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");
                e.HasOne<Order>()
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<Product>()
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
