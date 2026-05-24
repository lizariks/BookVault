using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookVault.Domain.Entities;

public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(300)]
    public required string Title { get; set; }

    [Required]
    [MaxLength(13)]
    public required string ISBN { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 99999.99)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; } = 0;
    
    [Required]
    public bool isAvailable { get; set; } = false;

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    [Required]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}