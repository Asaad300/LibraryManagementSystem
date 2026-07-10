using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models;

/// <summary>
/// Records every Issue or Return action.
/// Issue rows carry DueDate and LateFine.
/// </summary>
public class Transaction
{
    [Key]
    public int TransactionId { get; set; }

    public int BookId { get; set; }
    [ForeignKey(nameof(BookId))]
    public Book Book { get; set; } = null!;

    public int MemberId { get; set; }
    [ForeignKey(nameof(MemberId))]
    public Member Member { get; set; } = null!;

    /// <summary>"Issue" or "Return"</summary>
    [Required, MaxLength(10)]
    public string Action { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; } = DateTime.Now;

    /// <summary>Due date for Issue transactions (14 days after issue by default).</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Computed late fine in PKR (1 PKR per overdue day).</summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal LateFine { get; set; } = 0;

    /// <summary>
    /// For Issue rows — true once the book has been returned.
    /// Not meaningful for Return rows.
    /// </summary>
    public bool IsReturned { get; set; }
}
