using CinemaBookingSystem.Models;

namespace CinemaBookingSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int CategoriesCount { get; set; }
        public int CinemasCount { get; set; }
        public int MoviesCount { get; set; }
        public int ActorsCount { get; set; }
        public int AvailableMovies { get; set; }
        public int UnavailableMovies { get; set; }

        public List<ChartPoint> MoviesByMonth { get; set; } = new();
        public List<ChartPoint> MoviesByCategory { get; set; } = new();
        public List<ChartPoint> MoviesByCinema { get; set; } = new();
        public List<ChartPoint> TopActors { get; set; } = new();
        public List<Movie> RecentMovies { get; set; } = new();

        public string? TopCategory { get; set; }
        public string? TopCinema { get; set; }
        public Movie? LatestMovie { get; set; }
    }

    public class ChartPoint
    {
        public string Label { get; set; } = "";
        public int Value { get; set; }
    }
}