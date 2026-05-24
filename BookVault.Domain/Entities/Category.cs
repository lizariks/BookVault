using System.ComponentModel.DataAnnotations;

namespace BookVault.Domain.Entities;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}