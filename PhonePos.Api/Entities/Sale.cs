using System.ComponentModel.DataAnnotations;

namespace PhonePos.Api.Entities;

public class Sale
{
    [Key]
    public Guid SaleId { get; set; }

    [Required, MaxLength(50)]
    public string InvoiceNumber { get; set; } = null!;

    public Guid? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public Guid SaleAgentId { get; set; }
    public User? SaleAgent { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal SubTotal { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
}