using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

// New password from the profile page (the user is signed in)
public class UpdatePasswordVM : ChangePasswordVM
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = string.Empty;
}
