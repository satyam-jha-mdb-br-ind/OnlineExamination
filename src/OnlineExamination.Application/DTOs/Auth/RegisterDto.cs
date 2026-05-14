using System.ComponentModel.DataAnnotations;

namespace OnlineExamination.Application.DTOs.Auth;

/// <summary>
/// Data for user registration form.
/// WHY: We never pass raw entities to views. DTOs control exactly what data
/// the form collects and include validation attributes for client-side + server-side checks.
/// </summary>
public class RegisterDto
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a role")]
    [Display(Name = "Role")]
    public string Role { get; set; } = string.Empty;

    // --- Additional Fields for Students ---
    [Display(Name = "Phone Number")]
    [Phone(ErrorMessage = "Invalid phone format")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Home Address")]
    public string? Address { get; set; }

    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Display(Name = "Enrollment / Student ID")]
    public string? StudentId { get; set; }
}
