using Microsoft.AspNetCore.Authorization;
using CinemaBookingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Home page
        public IActionResult Index()
        {
            ViewBag.NowShowing = _context.Movies
                .Include(m => m.Cinema)
                .Where(m => m.Status)
                .OrderByDescending(m => m.Id)
                .Take(4)
                .ToList();

            ViewBag.Categories = _context.Categories.Take(4).ToList();
            ViewBag.Cinemas = _context.Cinemas.Take(3).ToList();

            return View();
        }

        // All movies + search + filters
        public IActionResult Movies(string? search, int? categoryId, int? cinemaId)
        {
            var movies = _context.Movies
                .Include(m => m.Cinema)
                .Include(m => m.Categories)
                .Where(m => m.Status)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                movies = movies.Where(m => m.Name.Contains(search));

            if (categoryId.HasValue)
                movies = movies.Where(m => m.Categories.Any(c => c.Id == categoryId.Value));

            if (cinemaId.HasValue)
                movies = movies.Where(m => m.CinemaId == cinemaId.Value);

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Cinemas = _context.Cinemas.ToList();
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.CinemaId = cinemaId;

            return View(movies.OrderByDescending(m => m.Id).ToList());
        }

        public IActionResult Details(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Cinema)
                .Include(m => m.Categories)
                .Include(m => m.Actors)
                .Include(m => m.SubImages)
                .FirstOrDefault(m => m.Id == id && m.Status);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        public IActionResult Cinemas() => View(_context.Cinemas.ToList());

        public IActionResult Categories() => View(_context.Categories.ToList());

        public IActionResult Actors() => View(_context.Actors.ToList());

        public IActionResult Privacy() => View();
    }
}