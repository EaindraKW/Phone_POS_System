using System.ComponentModel.DataAnnotations;

namespace PhonePos.Api.Entities;

public class Customer
{
    [Key]
    public Guid Id { get; set; }

    [Required, MaxLength(200)]
    public string CustomerName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string PhoneNumber { get; set; } = null!;

    [MaxLength(500)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}