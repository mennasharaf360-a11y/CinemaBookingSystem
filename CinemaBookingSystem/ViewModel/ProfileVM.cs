using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

public class ProfileVM
{
    [Required, StringLength(50), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    public string? UserName { get; set; }
    public string? Email { get; set; }

    [Phone, Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }
}
