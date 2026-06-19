using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhonePos.Api.Entities;
using PhonePos.Api.Models;
using PhonePos.Api.Repository;

namespace PhonePos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IRepository<User> _userRepo;

    public UsersController(IRepository<User> userRepo)
    {
        _userRepo = userRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userRepo.GetAllAsync();
        return Ok(users.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            Role = u.Role
        }));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _userRepo.GetAsync(id);
        if (user == null) return NotFound();
        return Ok(new UserDto { Id = user.Id, Username = user.Username, Role = user.Role });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        var existing = (await _userRepo.GetAllAsync(u => u.Username == dto.Username)).FirstOrDefault();
        if (existing != null) return BadRequest("Username already exists");

        using var hmac = new System.Security.Cryptography.HMACSHA512();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = dto.Username,
            PasswordSalt = hmac.Key,
            PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password)),
            Role = dto.Role
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync();
        return Ok(new UserDto { Id = user.Id, Username = user.Username, Role = user.Role });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateUserDto dto)
    {
        var user = await _userRepo.GetAsync(id);
        if (user == null) return NotFound();

        if (dto.Username != null) user.Username = dto.Username;
        if (dto.Role != null) user.Role = dto.Role;

        _userRepo.Update(user);
        await _userRepo.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var user = await _userRepo.GetAsync(id);
        if (user == null) return NotFound();

        _userRepo.Remove(user);
        await _userRepo.SaveChangesAsync();
        return NoContent();
    }
}