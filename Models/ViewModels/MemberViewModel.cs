using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels;

public class MemberViewModel
{
    public int MemberId { get; set; }

    [Required(ErrorMessage = "Seat number is required.")]
    [MaxLength(50)]
    public string SeatNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MaxLength(300)]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Role { get; set; } = "Student";

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }
}
