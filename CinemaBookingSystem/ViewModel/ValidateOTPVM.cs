using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

public class ValidateOTPVM
{
    [Required, StringLength(6, MinimumLength = 6)]
    public string OTP { get; set; } = string.Empty;
}
