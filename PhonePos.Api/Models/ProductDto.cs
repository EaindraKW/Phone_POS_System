using System.ComponentModel.DataAnnotations;

namespace PhonePos.Api.Models;

public class ProductDto
{
    public Guid Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? RAM { get; set; }
    public string? Storage { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public int StockQuantity { get; set; }
}

public class CreateProductDto
{
    [Required, MaxLength(50)]
    public string ProductCode { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Model { get; set; } = string.Empty;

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
}

public class UpdateProductDto
{
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Color { get; set; }
    public string? RAM { get; set; }
    public string? Storage { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? SalePrice { get; set; }
    public int? StockQuantity { get; set; }
}