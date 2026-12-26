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
    [Authorize(Roles = RoleConstants.MANAGER_ROLES)]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(string? q = null, int pg = 1)
        {
            const int pageSize = 10;
            var users = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                users = users.Where(u => u.UserName!.ToLower().Contains(term) || u.Email!.ToLower().Contains(term));
            }

            var totalPages = (int)Math.Ceiling(await users.CountAsync() / (double)pageSize);
            pg = Math.Clamp(pg, 1, Math.Max(totalPages, 1));

            var model = new UserWithFilterVM { Q = q, CurrentPage = pg, TotalPages = totalPages };

            foreach (var user in await users.OrderBy(u => u.UserName).Skip((pg - 1) * pageSize).Take(pageSize).ToListAsync())
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Users.Add(new UserRowVM
                {
                    Id = user.Id,
                    Name = $"{user.FirstName} {user.LastName}",
                    UserName = user.UserName ?? "",
                    Email = user.Email ?? "",
                    EmailConfirmed = user.EmailConfirmed,
                    Role = string.Join(", ", roles),
                    IsLocked = await _userManager.IsLockedOutAsync(user),
                    CanManage = CanManage(user, roles)
                });
            }

            ViewBag.Roles = await AssignableRolesAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Roles = await AssignableRolesAsync();
            return View(new CreateUserVM { Role = RoleConstants.CUSTOMER_ROLE });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserVM model)
        {
            var allowed = await AssignableRolesAsync();
            if (!allowed.Contains(model.Role))
                ModelState.AddModelError(nameof(model.Role), "You cannot assign this role.");

            if (model.UserName?.Contains('@') == true)
                ModelState.AddModelError(nameof(model.UserName), "The user name cannot contain @.");

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    UserName = model.UserName,
                    Email = model.Email,
                    Address = model.Address,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                    result = await _userManager.AddToRoleAsync(user, model.Role);

                if (result.Succeeded)
                {
                    TempData["success_notification"] = $"{user.UserName} was added.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewBag.Roles = allowed;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var current = await _userManager.GetRolesAsync(user);
            if (!CanManage(user, current) || !(await AssignableRolesAsync()).Contains(role))
                return Forbid();

            await _userManager.RemoveFromRolesAsync(user, current);
            await _userManager.AddToRoleAsync(user, role);
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["success_notification"] = $"{user.UserName} is now {role}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Lock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            // Checked on the server, so a hand-made request cannot lock the Super Admin
            if (roles.Contains(RoleConstants.SUPER_ADMIN_ROLE))
            {
                TempData["error_notification"] = "The Super Admin account cannot be locked.";
                return RedirectToAction(nameof(Index));
            }

            if (!CanManage(user, roles))
                return Forbid();

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            await _userManager.UpdateSecurityStampAsync(user); // signs the user out

            TempData["success_notification"] = $"{user.UserName} was locked.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            if (!CanManage(user, await _userManager.GetRolesAsync(user)))
                return Forbid();

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);

            TempData["success_notification"] = $"{user.UserName} was unlocked.";
            return RedirectToAction(nameof(Index));
        }

        // Nobody manages the Super Admin or themselves, and only lower ranks can be managed
        private bool CanManage(ApplicationUser target, IList<string> targetRoles)
        {
            if (targetRoles.Contains(RoleConstants.SUPER_ADMIN_ROLE) || target.Id == _userManager.GetUserId(User))
                return false;

            return RoleConstants.Rank(targetRoles) < MyRank();
        }

        private int MyRank() => RoleConstants.Rank(RoleConstants.BuiltIn.Where(User.IsInRole));

        private async Task<List<string>> AssignableRolesAsync()
        {
            var roles = await _roleManager.Roles.Select(r => r.Name!).OrderBy(n => n).ToListAsync();
            var rank = MyRank();
            return roles.Where(r => RoleConstants.Rank(new[] { r }) < rank).ToList();
        }
    }
}
