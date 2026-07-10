using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels;

public class StudentProfileViewModel
{
    public int MemberId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "Invalid email.")]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    /// <summary>Leave blank to keep existing password.</summary>
    [MaxLength(100)]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    [MaxLength(100)]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string? ConfirmPassword { get; set; }
}
