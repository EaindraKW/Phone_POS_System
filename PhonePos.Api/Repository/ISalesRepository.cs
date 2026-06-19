using PhonePos.Api.Entities;
using PhonePos.Api.Models;

namespace PhonePos.Api.Repository;

public interface ISalesRepository
{
    Task<Sale> CreateSaleAsync(Sale sale, List<SaleItemStockUpdate> stockUpdates);
    Task<DailySalesReportDto> GetDailyReportAsync(DateTime date);
    Task<MonthlySalesReportDto> GetMonthlyReportAsync(int year, int month);
    Task<IEnumerable<Sale>> GetSalesHistoryAsync(DateTime? from, DateTime? to, int limit = 100);
    Task<Sale?> GetSaleByIdAsync(Guid saleId);
}

public class SaleItemStockUpdate
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}