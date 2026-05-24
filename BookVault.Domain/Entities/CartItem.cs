using System.ComponentModel.DataAnnotations;

namespace BookVault.Domain.Entities;

public class CartItem
{
    public int Id { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}