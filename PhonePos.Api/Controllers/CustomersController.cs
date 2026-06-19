using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhonePos.Api.Entities;
using PhonePos.Api.Models;
using PhonePos.Api.Repository;

namespace PhonePos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ICustomerRepository _customerRepo;

    public CustomersController(ICustomerRepository customerRepo)
    {
        _customerRepo = customerRepo;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> Search([FromQuery] string? search)
    {
        var customers = await _customerRepo.SearchAsync(search);
        return Ok(customers.Select(c => new CustomerDto
        {
            Id = c.Id,
            CustomerName = c.CustomerName,
            PhoneNumber = c.PhoneNumber,
            Address = c.Address,
            CreatedAt = c.CreatedAt
        }));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var customer = await _customerRepo.GetByIdAsync(id);
        if (customer == null) return NotFound();
        return Ok(new CustomerDto
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            PhoneNumber = customer.PhoneNumber,
            Address = customer.Address,
            CreatedAt = customer.CreatedAt
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> Create(CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            CustomerName = dto.CustomerName,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address
        };
        await _customerRepo.AddAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Sale")]
    public async Task<IActionResult> Update(Guid id, UpdateCustomerDto dto)
    {
        var customer = await _customerRepo.GetByIdAsync(id);
        if (customer == null) return NotFound();

        if (dto.CustomerName != null) customer.CustomerName = dto.CustomerName;
        if (dto.PhoneNumber != null) customer.PhoneNumber = dto.PhoneNumber;
        if (dto.Address != null) customer.Address = dto.Address;

        await _customerRepo.UpdateAsync(customer);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _customerRepo.DeleteAsync(id);
        return NoContent();
    }
}