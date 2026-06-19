using System.ComponentModel.DataAnnotations;

namespace PhonePos.Api.Entities;

public class Product
{
    [Key]
    public Guid Id { get; set; }

    [Required, MaxLength(50)]
    public string ProductCode { get; set; } = null!;

    [Required, MaxLength(200)]
    public string ProductName { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Brand { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Model { get; set; } = null!;

    [MaxLength(50)]
    public string? Color { get; set; }

    [MaxLength(20)]
    public string? RAM { get; set; }

    [MaxLength(20)]
    public string? Storage { get; set; }

    [Required]
    public decimal PurchasePrice { get; set; }

    [Required]
    public decimal SalePrice { get; set; }

    [Required]
    public int StockQuantity { get; set; }

    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}