using System.ComponentModel.DataAnnotations;

namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>Input for customer self-registration and for an employee creating a customer account.</summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(100)]
    [Display(Name = "Your name")]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your organisation.")]
    [StringLength(150)]
    public string Organisation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter an email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "The password must be at least 8 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "The two passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
