using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models;

/// <summary>
/// A student can reserve an unavailable book.
/// The Admin sees pending reservations when a book is returned.
/// </summary>
public class Reservation
{
    [Key]
    public int ReservationId { get; set; }

    public int BookId { get; set; }
    [ForeignKey(nameof(BookId))]
    public Book Book { get; set; } = null!;

    public int MemberId { get; set; }
    [ForeignKey(nameof(MemberId))]
    public Member Member { get; set; } = null!;

    public DateTime ReservedAt { get; set; } = DateTime.Now;

    /// <summary>"Pending" | "Fulfilled" | "Cancelled"</summary>
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";
}
