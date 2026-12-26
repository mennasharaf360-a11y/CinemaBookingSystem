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
    public class ActorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ActorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var actors = _context.Actors.Include(a => a.Movies).ToList();
            return View(actors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Actor actor, IFormFile? file)
        {
            actor.Img = ImageHelper.Save(file, "actors");

            _context.Actors.Add(actor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var actor = _context.Actors.Find(id);
            if (actor == null)
                return NotFound();

            return View(actor);
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult Edit(Actor actor, IFormFile? file)
        {
            var oldActor = _context.Actors.AsNoTracking().FirstOrDefault(a => a.Id == actor.Id);
            if (oldActor == null)
                return NotFound();

            var newImg = ImageHelper.Save(file, "actors");
            if (newImg != null)
            {
                ImageHelper.Delete(oldActor.Img, "actors");
                actor.Img = newImg;
            }
            else
            {
                actor.Img = oldActor.Img;
            }

            _context.Actors.Update(actor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var actor = _context.Actors.Find(id);
            if (actor == null)
                return NotFound();

            ImageHelper.Delete(actor.Img, "actors");

            _context.Actors.Remove(actor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}