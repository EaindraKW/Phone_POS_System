namespace PhonePos.Api.Models;

public class SaleRequestDto
{
    public Guid? CustomerId { get; set; }
    public Guid SaleAgentId { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public List<SaleItemDto> Items { get; set; } = new();
}

public class SaleItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}