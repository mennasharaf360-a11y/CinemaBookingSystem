using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.ViewModels;

public class CreateUserVM : RegisterVM
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
