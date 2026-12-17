using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.Models;

public class Actor
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Img { get; set; }

    public List<Movie> Movies { get; set; } = new();
}