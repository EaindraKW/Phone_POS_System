using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhonePos.Api.Entities;
using PhonePos.Api.Models;
using PhonePos.Api.Repository;

namespace PhonePos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepo;

    public ProductsController(IProductRepository productRepo)
    {
        _productRepo = productRepo;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] string? search)
    {
        var products = await _productRepo.SearchAsync(search);
        return Ok(products.Select(p => new ProductDto
        {
            Id = p.Id,
            ProductCode = p.ProductCode,
            ProductName = p.ProductName,
            Brand = p.Brand,
            Model = p.Model,
            Color = p.Color,
            RAM = p.RAM,
            Storage = p.Storage,
            PurchasePrice = p.PurchasePrice,
            SalePrice = p.SalePrice,
            StockQuantity = p.StockQuantity
        }));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null) return NotFound();
        return Ok(new ProductDto
        {
            Id = product.Id,
            ProductCode = product.ProductCode,
            ProductName = product.ProductName,
            Brand = product.Brand,
            Model = product.Model,
            Color = product.Color,
            RAM = product.RAM,
            Storage = product.Storage,
            PurchasePrice = product.PurchasePrice,
            SalePrice = product.SalePrice,
            StockQuantity = product.StockQuantity
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            ProductCode = dto.ProductCode,
            ProductName = dto.ProductName,
            Brand = dto.Brand,
            Model = dto.Model,
            Color = dto.Color,
            RAM = dto.RAM,
            Storage = dto.Storage,
            PurchasePrice = dto.PurchasePrice,
            SalePrice = dto.SalePrice,
            StockQuantity = dto.StockQuantity
        };
        await _productRepo.AddAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateProductDto dto)
    {
        var product = await _productRepo.GetByIdAsync(id);
        if (product == null) return NotFound();

        if (dto.ProductCode != null) product.ProductCode = dto.ProductCode;
        if (dto.ProductName != null) product.ProductName = dto.ProductName;
        if (dto.Brand != null) product.Brand = dto.Brand;
        if (dto.Model != null) product.Model = dto.Model;
        if (dto.Color != null) product.Color = dto.Color;
        if (dto.RAM != null) product.RAM = dto.RAM;
        if (dto.Storage != null) product.Storage = dto.Storage;
        if (dto.PurchasePrice.HasValue) product.PurchasePrice = dto.PurchasePrice.Value;
        if (dto.SalePrice.HasValue) product.SalePrice = dto.SalePrice.Value;
        if (dto.StockQuantity.HasValue) product.StockQuantity = dto.StockQuantity.Value;

        await _productRepo.UpdateAsync(product);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _productRepo.DeleteAsync(id);
        return NoContent();
    }
}