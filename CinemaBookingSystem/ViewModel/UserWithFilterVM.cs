namespace CinemaBookingSystem.ViewModels;

public class UserWithFilterVM
{
    public List<UserRowVM> Users { get; set; } = new();
    public string? Q { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
}
