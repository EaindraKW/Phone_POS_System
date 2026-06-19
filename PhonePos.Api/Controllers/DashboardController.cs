using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhonePos.Api.Data;
using PhonePos.Api.Models;

namespace PhonePos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _ctx;

    public DashboardController(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var todaySales = await _ctx.Sales
            .Where(s => s.TransactionDate >= today)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        var monthlySales = await _ctx.Sales
            .Where(s => s.TransactionDate >= monthStart)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        var totalProducts = await _ctx.Products.CountAsync();
        var totalCustomers = await _ctx.Customers.CountAsync();

        var lowStockProducts = await _ctx.Products
            .Where(p => p.StockQuantity <= 5)
            .Select(p => new LowStockProductDto
            {
                Id = p.Id,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                StockQuantity = p.StockQuantity
            })
            .ToListAsync();

        return Ok(new DashboardDto
        {
            TodaySalesAmount = todaySales,
            MonthlySalesAmount = monthlySales,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers,
            LowStockProducts = lowStockProducts
        });
    }
}