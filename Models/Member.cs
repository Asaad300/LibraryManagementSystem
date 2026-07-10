using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

/// <summary>
/// Represents a registered library member.
/// Role is either "Admin" (Kazim Hussain) or "Student" (everyone else).
/// </summary>
public class Member
{
    [Key]
    public int MemberId { get; set; }

    /// <summary>Seat / roll number (e.g. EB25210106039).</summary>
    [Required, MaxLength(50)]
    public string SeatNumber { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    /// <summary>BCrypt-hashed password.</summary>
    [Required, MaxLength(300)]
    public string Password { get; set; } = string.Empty;

    /// <summary>"Admin" or "Student".</summary>
    [Required, MaxLength(20)]
    public string Role { get; set; } = "Student";

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
