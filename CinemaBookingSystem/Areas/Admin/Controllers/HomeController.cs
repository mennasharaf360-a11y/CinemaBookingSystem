using CinemaBookingSystem.Utilities;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;
using CinemaBookingSystem.Data;
using CinemaBookingSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConstants.STAFF_ROLES)]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var movies = _context.Movies
                .AsNoTracking()
                .Include(m => m.Cinema)
                .Include(m => m.Categories)
                .Include(m => m.Actors)
                .ToList();

            var model = new DashboardViewModel
            {
                CategoriesCount = _context.Categories.Count(),
                CinemasCount = _context.Cinemas.Count(),
                MoviesCount = movies.Count,
                ActorsCount = _context.Actors.Count(),

                AvailableMovies = movies.Count(m => m.Status),
                UnavailableMovies = movies.Count(m => !m.Status),

                MoviesByMonth = movies
                    .GroupBy(m => new DateTime(m.DateTime.Year, m.DateTime.Month, 1))
                    .OrderBy(g => g.Key)
                    .TakeLast(12)
                    .Select(g => new ChartPoint
                    {
                        Label = g.Key.ToString("MMM yyyy", CultureInfo.InvariantCulture),
                        Value = g.Count()
                    })
                    .ToList(),

                MoviesByCategory = movies
                    .SelectMany(m => m.Categories)
                    .GroupBy(c => c.Name)
                    .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
                    .OrderByDescending(p => p.Value)
                    .ToList(),

                MoviesByCinema = movies
                    .Where(m => m.Cinema != null)
                    .GroupBy(m => m.Cinema!.Name)
                    .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
                    .OrderByDescending(p => p.Value)
                    .ToList(),

                TopActors = movies
                    .SelectMany(m => m.Actors)
                    .GroupBy(a => a.Name)
                    .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
                    .OrderByDescending(p => p.Value)
                    .Take(6)
                    .ToList(),

                RecentMovies = movies
                    .OrderByDescending(m => m.Id)
                    .Take(5)
                    .ToList()
            };

            model.TopCategory = model.MoviesByCategory.FirstOrDefault()?.Label;
            model.TopCinema = model.MoviesByCinema.FirstOrDefault()?.Label;
            model.LatestMovie = model.RecentMovies.FirstOrDefault();

            return View(model);
        }
    }
}