using System.ComponentModel.DataAnnotations;

namespace BookVault.Domain.Entities;

public class Author
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }

    [MaxLength(2000)]
    public string Bio { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}