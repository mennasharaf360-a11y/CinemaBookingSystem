using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

public class ForgetPasswordVM
{
    [Required, Display(Name = "User name or email")]
    public string UserNameOrEmail { get; set; } = string.Empty;
}
