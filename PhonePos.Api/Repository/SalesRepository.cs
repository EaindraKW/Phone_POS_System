using Microsoft.EntityFrameworkCore;
using PhonePos.Api.Data;
using PhonePos.Api.Entities;
using PhonePos.Api.Models;

namespace PhonePos.Api.Repository;

public class SalesRepository : Repository<Sale>, ISalesRepository
{
    public SalesRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<Sale> CreateSaleAsync(Sale sale, List<SaleItemStockUpdate> stockUpdates)
    {
        await using var tx = await _ctx.Database.BeginTransactionAsync();
        try
        {
            await _set.AddAsync(sale);

            foreach (var su in stockUpdates)
            {
                var product = await _ctx.Products.FindAsync(su.ProductId);
                if (product == null || product.StockQuantity < su.Quantity)
                    throw new InvalidOperationException($"Product {su.ProductId} has insufficient stock.");
                product.StockQuantity -= su.Quantity;
                _ctx.Products.Update(product);
            }

            await _ctx.SaveChangesAsync();
            await tx.CommitAsync();
            return sale;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<DailySalesReportDto> GetDailyReportAsync(DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);

        var salesQuery = _ctx.Sales
            .Include(s => s.Customer)
            .Where(s => s.TransactionDate >= start && s.TransactionDate < end);

        var totalRevenue = await salesQuery.SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;
        var totalTax = await salesQuery.SumAsync(s => (decimal?)s.TaxAmount) ?? 0m;
        var totalDiscount = await salesQuery.SumAsync(s => (decimal?)s.DiscountAmount) ?? 0m;
        var transactionCount = await salesQuery.CountAsync();

        var salesList = await salesQuery
            .Select(s => new DailySaleItemDto
            {
                SaleId = s.SaleId,
                InvoiceNumber = s.InvoiceNumber,
                CustomerName = s.Customer != null ? s.Customer.CustomerName : "Walk-in",
                SaleDate = s.TransactionDate,
                TotalAmount = s.TotalAmount,
                PaymentMethod = s.PaymentMethod
            })
            .ToListAsync();

        return new DailySalesReportDto
        {
            Date = start,
            TotalRevenue = totalRevenue,
            TotalTax = totalTax,
            TotalDiscount = totalDiscount,
            TransactionCount = transactionCount,
            Sales = salesList
        };
    }

    public async Task<MonthlySalesReportDto> GetMonthlyReportAsync(int year, int month)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);

        var salesQuery = _ctx.Sales.Where(s => s.TransactionDate >= start && s.TransactionDate < end);
        var revenue = await salesQuery.SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;
        var transactions = await salesQuery.CountAsync();

        var totalQuantity = await _ctx.SaleDetails
            .Where(sd => sd.Sale != null && sd.Sale.TransactionDate >= start && sd.Sale.TransactionDate < end)
            .SumAsync(sd => (int?)sd.Quantity) ?? 0;

        var topSelling = await _ctx.SaleDetails
            .Where(sd => sd.Sale != null && sd.Sale.TransactionDate >= start && sd.Sale.TransactionDate < end)
            .Include(sd => sd.Product)
            .GroupBy(sd => sd.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(x => x.Quantity)
            .Take(10)
            .ToListAsync();

        var topSellingDtos = new List<TopSellingDto>();
        foreach (var item in topSelling)
        {
            var product = await _ctx.Products.FindAsync(item.ProductId);
            topSellingDtos.Add(new TopSellingDto
            {
                ProductId = item.ProductId,
                ProductName = product?.ProductName ?? "Unknown",
                Quantity = item.Quantity,
                Revenue = item.Revenue
            });
        }

        return new MonthlySalesReportDto
        {
            Year = year,
            Month = month,
            Revenue = revenue,
            TransactionCount = transactions,
            TotalQuantitySold = totalQuantity,
            TopSelling = topSellingDtos
        };
    }

    public async Task<IEnumerable<Sale>> GetSalesHistoryAsync(DateTime? from, DateTime? to, int limit = 100)
    {
        var q = _ctx.Sales.Include(s => s.Customer).Include(s => s.SaleDetails).ThenInclude(sd => sd.Product).AsQueryable();
        if (from.HasValue) q = q.Where(s => s.TransactionDate >= from.Value);
        if (to.HasValue) q = q.Where(s => s.TransactionDate < to.Value);
        return await q.OrderByDescending(s => s.TransactionDate).Take(limit).ToListAsync();
    }

    public async Task<Sale?> GetSaleByIdAsync(Guid saleId)
        => await _ctx.Sales.Include(s => s.Customer).Include(s => s.SaleDetails).ThenInclude(sd => sd.Product).FirstOrDefaultAsync(s => s.SaleId == saleId);
}