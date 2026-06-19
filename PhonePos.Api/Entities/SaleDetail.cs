using System.ComponentModel.DataAnnotations;

namespace PhonePos.Api.Entities;

public class SaleDetail
{
    [Key]
    public Guid SaleDetailId { get; set; }

    public Guid SaleId { get; set; }
    public Sale? Sale { get; set; }

    public Guid ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }
}