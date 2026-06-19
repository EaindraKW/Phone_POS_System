using System.ComponentModel.DataAnnotations;

namespace PhonePos.Api.Entities;

public class User
{
    [Key]
    public Guid Id { get; set; }

    [Required, MaxLength(100)]
    public string Username { get; set; } = null!;

    [Required]
    public byte[] PasswordHash { get; set; } = null!;

    [Required]
    public byte[] PasswordSalt { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Role { get; set; } = null!;
}