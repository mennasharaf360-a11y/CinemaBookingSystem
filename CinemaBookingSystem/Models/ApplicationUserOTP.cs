namespace CinemaBookingSystem.Models;

public class ApplicationUserOTP
{
    public int Id { get; set; }
    public string OTP { get; set; } = string.Empty;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiredAt { get; set; } = DateTime.UtcNow.AddMinutes(10);
    public bool IsUsed { get; set; }
    public int Attempts { get; set; }
    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser ApplicationUser { get; set; } = null!;
}
