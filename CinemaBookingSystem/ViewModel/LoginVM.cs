using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

public class LoginVM
{
    [Required, Display(Name = "User name or email")]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}
