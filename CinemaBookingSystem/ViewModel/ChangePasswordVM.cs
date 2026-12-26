using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

// New password after "forgot password"
public class ChangePasswordVM
{
    [Required, DataType(DataType.Password), Display(Name = "New password")]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
