using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models;

/// <summary>
/// Represents a book in the library catalogue.
/// RemainingCopies is always computed as TotalCopies - IssuedCopies.
/// </summary>
public class Book
{
    [Key]
    public int BookId { get; set; }

    [Required, MaxLength(300)]
    public string BookName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Author { get; set; } = string.Empty;

    /// <summary>Broad category e.g. "Fiction", "Technology".</summary>
    [MaxLength(100)]
    public string? Category { get; set; }

    /// <summary>Fine-grained genre e.g. "Mystery", "Data Science".</summary>
    [MaxLength(100)]
    public string? Genre { get; set; }

    [MaxLength(30)]
    public string? ISBN { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Total copies cannot be negative.")]
    public int TotalCopies { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Issued copies cannot be negative.")]
    public int IssuedCopies { get; set; }

    /// <summary>Computed column — always TotalCopies - IssuedCopies.</summary>
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int RemainingCopies { get; set; }

    /// <summary>Name of the last member the book was issued to.</summary>
    [MaxLength(150)]
    public string? LastIssuedTo { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Transaction>  Transactions  { get; set; } = new List<Transaction>();
    public ICollection<Reservation>  Reservations  { get; set; } = new List<Reservation>();
}
