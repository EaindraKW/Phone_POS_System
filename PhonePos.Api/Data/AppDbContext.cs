using Microsoft.EntityFrameworkCore;
using PhonePos.Api.Entities;

namespace PhonePos.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        builder.Entity<Product>().HasIndex(p => p.ProductCode).IsUnique();
        builder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();

        builder.Entity<Sale>()
            .HasMany(s => s.SaleDetails)
            .WithOne(sd => sd.Sale!)
            .HasForeignKey(sd => sd.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Sale>()
            .Property(s => s.DiscountAmount)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(s => s.SubTotal)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(s => s.TaxAmount)
            .HasPrecision(18, 2);

        builder.Entity<Sale>()
            .Property(s => s.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .Property(p => p.PurchasePrice)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .Property(p => p.SalePrice)
            .HasPrecision(18, 2);

        builder.Entity<SaleDetail>()
            .Property(sd => sd.UnitPrice)
            .HasPrecision(18, 2);

        builder.Entity<SaleDetail>()
            .Property(sd => sd.TotalPrice)
            .HasPrecision(18, 2);
    }
}