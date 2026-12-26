using CinemaBookingSystem.Utilities;
using Microsoft.AspNetCore.Authorization;
using CinemaBookingSystem.Data;
using CinemaBookingSystem.Helpers;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConstants.STAFF_ROLES)]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovieController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search)
        {
            var movies = _context.Movies
             .Include(m => m.Cinema)
             .Include(m => m.Categories)
             .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                movies = movies.Where(m => m.Name.Contains(search));
            }

            return View(movies.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadLists();
            var now = DateTime.Now;
            return View(new Movie
            {
                DateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0),
                Status = true
            });
        }
        [HttpPost]
        public IActionResult Create(Movie movie, IFormFile? mainImg, List<IFormFile>? subImgs,
                                    int[] categoryIds, int[] actorIds)
        {
            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(movie);
            }

            movie.MainImg = ImageHelper.Save(mainImg, "movies");
            movie.Categories = _context.Categories.Where(c => categoryIds.Contains(c.Id)).ToList();
            movie.Actors = _context.Actors.Where(a => actorIds.Contains(a.Id)).ToList();
            AddSubImages(movie, subImgs);

            _context.Movies.Add(movie);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = GetMovieWithRelations(id);
            if (movie == null)
                return NotFound();

            LoadLists();
            return View(movie);
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult Edit(Movie movie, IFormFile? mainImg, List<IFormFile>? subImgs,
                                  int[] categoryIds, int[] actorIds)
        {
            var existing = GetMovieWithRelations(movie.Id);
            if (existing == null)
                return NotFound();

            existing.Name = movie.Name;
            existing.Description = movie.Description;
            existing.Price = movie.Price;
            existing.Status = movie.Status;
            existing.DateTime = movie.DateTime;
            existing.CinemaId = movie.CinemaId;
            existing.Rating = movie.Rating;
            existing.Duration = movie.Duration;

            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(existing);
            }

            var newImg = ImageHelper.Save(mainImg, "movies");
            if (newImg != null)
            {
                ImageHelper.Delete(existing.MainImg, "movies");
                existing.MainImg = newImg;
            }

            existing.Categories.Clear();
            existing.Categories.AddRange(_context.Categories.Where(c => categoryIds.Contains(c.Id)));

            existing.Actors.Clear();
            existing.Actors.AddRange(_context.Actors.Where(a => actorIds.Contains(a.Id)));

            AddSubImages(existing, subImgs);

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult DeleteSubImage(int id)
        {
            var sub = _context.Set<MovieSubImage>().Find(id);
            if (sub == null)
                return NotFound();

            var movieId = sub.MovieId;
            ImageHelper.Delete(sub.Img, "movies");

            _context.Remove(sub);
            _context.SaveChanges();
            return RedirectToAction("Edit", new { id = movieId });
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.SubImages)
                .FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();

            ImageHelper.Delete(movie.MainImg, "movies");
            foreach (var sub in movie.SubImages)
                ImageHelper.Delete(sub.Img, "movies");

            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        private Movie? GetMovieWithRelations(int id)
        {
            return _context.Movies
                .Include(m => m.Categories)
                .Include(m => m.Actors)
                .Include(m => m.SubImages)
                .FirstOrDefault(m => m.Id == id);
        }

        private void AddSubImages(Movie movie, List<IFormFile>? files)
        {
            if (files == null) return;

            foreach (var file in files)
            {
                var name = ImageHelper.Save(file, "movies");
                if (name != null)
                    movie.SubImages.Add(new MovieSubImage { Img = name });
            }
        }

        private void LoadLists()
        {
            ViewBag.Cinemas = new SelectList(_context.Cinemas.ToList(), "Id", "Name");
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Actors = _context.Actors.ToList();
        }
    }
}