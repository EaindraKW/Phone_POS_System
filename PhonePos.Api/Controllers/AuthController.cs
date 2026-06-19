using Microsoft.AspNetCore.Mvc;
using PhonePos.Api.Entities;
using PhonePos.Api.Models;
using PhonePos.Api.Repository;
using PhonePos.Api.CustomTokenProvider;

namespace PhonePos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRepository<User> _userRepo;
    private readonly ITokenService _tokenService;

    public AuthController(IRepository<User> userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var existing = (await _userRepo.GetAllAsync(u => u.Username == dto.Username)).FirstOrDefault();
        if (existing != null) return BadRequest("Username exists");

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
        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = (await _userRepo.GetAllAsync(u => u.Username == dto.Username)).FirstOrDefault();
        if (user == null) return Unauthorized();

        using var hmac = new System.Security.Cryptography.HMACSHA512(user.PasswordSalt);
        var computed = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password));
        if (!computed.SequenceEqual(user.PasswordHash)) return Unauthorized();

        var token = _tokenService.CreateToken(user);
        return Ok(new { token });
    }
}
