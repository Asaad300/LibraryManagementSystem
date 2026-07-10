using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels;

public class BookViewModel
{
    public int BookId { get; set; }

    [Required(ErrorMessage = "Book name is required.")]
    [MaxLength(300)]
    public string BookName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [MaxLength(200)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Category { get; set; }

    [MaxLength(100)]
    public string? Genre { get; set; }

    [MaxLength(30)]
    public string? ISBN { get; set; }

    [Required(ErrorMessage = "Total copies is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Total copies must be at least 1.")]
    public int TotalCopies { get; set; }
}
