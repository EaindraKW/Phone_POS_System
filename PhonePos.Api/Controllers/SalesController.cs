using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhonePos.Api.Models;
using PhonePos.Api.Repository;
using PhonePos.Api.Entities;

namespace PhonePos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly ISalesRepository _salesRepo;
    private readonly IProductRepository _productRepo;
    private static int _invoiceCounter = 1000;

    public SalesController(ISalesRepository salesRepo, IProductRepository productRepo)
    {
        _salesRepo = salesRepo;
        _productRepo = productRepo;
    }

    [HttpPost]
    [Authorize(Roles = "Sale,Admin")]
    public async Task<IActionResult> CreateSale(SaleRequestDto req)
    {
        var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Interlocked.Increment(ref _invoiceCounter)}";

        var sale = new Sale
        {
            SaleId = Guid.NewGuid(),
            InvoiceNumber = invoiceNumber,
            CustomerId = req.CustomerId,
            SaleAgentId = req.SaleAgentId,
            DiscountAmount = req.DiscountAmount,
            TransactionDate = DateTime.UtcNow,
            PaymentMethod = req.PaymentMethod,
            SaleDetails = req.Items.Select(i => new SaleDetail
            {
                SaleDetailId = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.UnitPrice * i.Quantity
            }).ToList()
        };

        sale.SubTotal = sale.SaleDetails.Sum(sd => sd.TotalPrice);
        sale.TaxAmount = Math.Round((sale.SubTotal - sale.DiscountAmount) * 0.12m, 2);
        sale.TotalAmount = sale.SubTotal - sale.DiscountAmount + sale.TaxAmount;

        var stockUpdates = req.Items.Select(i => new SaleItemStockUpdate
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity
        }).ToList();

        var created = await _salesRepo.CreateSaleAsync(sale, stockUpdates);
        return Ok(new { saleId = created.SaleId, invoiceNumber });
    }

    [HttpGet("history")]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> GetHistory([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int limit = 100)
    {
        var sales = await _salesRepo.GetSalesHistoryAsync(from, to, limit);
        return Ok(sales.Select(s => new
        {
            s.SaleId,
            s.InvoiceNumber,
            CustomerName = s.Customer != null ? s.Customer.CustomerName : "Walk-in",
            s.TotalAmount,
            s.DiscountAmount,
            s.TaxAmount,
            s.PaymentMethod,
            s.TransactionDate,
            Items = s.SaleDetails.Select(sd => new
            {
                sd.ProductId,
                ProductName = sd.Product != null ? sd.Product.ProductName : "Unknown",
                sd.Quantity,
                sd.UnitPrice,
                sd.TotalPrice
            })
        }));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> GetSaleById(Guid id)
    {
        var sale = await _salesRepo.GetSaleByIdAsync(id);
        if (sale == null) return NotFound();
        return Ok(new
        {
            sale.SaleId,
            sale.InvoiceNumber,
            CustomerName = sale.Customer != null ? sale.Customer.CustomerName : "Walk-in",
            sale.SubTotal,
            sale.DiscountAmount,
            sale.TaxAmount,
            sale.TotalAmount,
            sale.PaymentMethod,
            sale.TransactionDate,
            Items = sale.SaleDetails.Select(sd => new
            {
                sd.ProductId,
                ProductName = sd.Product != null ? sd.Product.ProductName : "Unknown",
                sd.Quantity,
                sd.UnitPrice,
                sd.TotalPrice
            })
        });
    }

    [HttpGet("daily")]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> DailyReport([FromQuery] DateTime date)
    {
        var r = await _salesRepo.GetDailyReportAsync(date);
        return Ok(r);
    }

    [HttpGet("monthly")]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> MonthlyReport([FromQuery] int year, [FromQuery] int month)
    {
        return Ok(await _salesRepo.GetMonthlyReportAsync(year, month));
    }
}