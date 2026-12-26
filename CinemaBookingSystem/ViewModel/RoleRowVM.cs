namespace CinemaBookingSystem.ViewModels;

public class RoleRowVM
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UsersCount { get; set; }
    public bool IsBuiltIn { get; set; }
}
