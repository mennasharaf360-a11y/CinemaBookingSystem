using CinemaBookingSystem.Utilities;
using Microsoft.AspNetCore.Authorization;
using CinemaBookingSystem.Data;
using CinemaBookingSystem.Helpers;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConstants.STAFF_ROLES)]
    public class CinemaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CinemaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cinemas = _context.Cinemas.ToList();
            return View(cinemas);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cinema cinema, IFormFile? file)
        {
            cinema.Img = ImageHelper.Save(file, "cinemas");

            _context.Cinemas.Add(cinema);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cinema = _context.Cinemas.Find(id);
            if (cinema == null)
                return NotFound();

            return View(cinema);
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult Edit(Cinema cinema, IFormFile? file)
        {
            var oldCinema = _context.Cinemas.AsNoTracking().FirstOrDefault(c => c.Id == cinema.Id);
            if (oldCinema == null)
                return NotFound();

            var newImg = ImageHelper.Save(file, "cinemas");
            if (newImg != null)
            {
                ImageHelper.Delete(oldCinema.Img, "cinemas");
                cinema.Img = newImg;
            }
            else
            {
                cinema.Img = oldCinema.Img;
            }

            _context.Cinemas.Update(cinema);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var cinema = _context.Cinemas.Find(id);
            if (cinema == null)
                return NotFound();

            ImageHelper.Delete(cinema.Img, "cinemas");

            _context.Cinemas.Remove(cinema);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}