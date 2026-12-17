using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.Models;

public class Movie
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, 100000)]

    public decimal Price { get; set; }
    public bool Status { get; set; }
    public DateTime DateTime { get; set; }
    public string? MainImg { get; set; }
    [Range(0, 10)]
    public double? Rating { get; set; }

    [Range(1, 600)]
    public int? Duration { get; set; }

    public int CinemaId { get; set; }
    public Cinema? Cinema { get; set; }
    public List<Category> Categories { get; set; } = new();
    public List<Actor> Actors { get; set; } = new();
    public List<MovieSubImage> SubImages { get; set; } = new();
}