namespace PhonePos.Api.Models;

public class DashboardDto
{
    public decimal TodaySalesAmount { get; set; }
    public decimal MonthlySalesAmount { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public List<LowStockProductDto> LowStockProducts { get; set; } = new();
}

public class LowStockProductDto
{
    public Guid Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}