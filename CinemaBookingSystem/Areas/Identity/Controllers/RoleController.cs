using CinemaBookingSystem.Utilities;
using CinemaBookingSystem.Models;
using CinemaBookingSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Identity.Controllers
{
    [Area(AreaConstants.IDENTITY_AREA)]
    [Authorize(Roles = RoleConstants.SUPER_ADMIN_ROLE)]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleController(RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var rows = new List<RoleRowVM>();

            foreach (var role in await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync())
            {
                rows.Add(new RoleRowVM
                {
                    Id = role.Id,
                    Name = role.Name!,
                    UsersCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count,
                    IsBuiltIn = RoleConstants.BuiltIn.Contains(role.Name)
                });
            }

            return View(rows);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string? name)
        {
            name = name?.Trim();
            if (string.IsNullOrEmpty(name) || name.Contains(','))
            {
                TempData["error_notification"] = "Enter a role name without commas.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(name));
            if (result.Succeeded)
                TempData["success_notification"] = $"Role {name} was created.";
            else
                TempData["error_notification"] = string.Join(" ", result.Errors.Select(e => e.Description));

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return NotFound();

            if (RoleConstants.BuiltIn.Contains(role.Name))
                TempData["error_notification"] = "Built-in roles cannot be deleted.";
            else if ((await _userManager.GetUsersInRoleAsync(role.Name!)).Any())
                TempData["error_notification"] = "Move the users to another role before deleting this one.";
            else
            {
                await _roleManager.DeleteAsync(role);
                TempData["success_notification"] = $"Role {role.Name} was deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
