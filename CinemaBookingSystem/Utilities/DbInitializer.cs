using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Utilities;

// Runs at startup: applies migrations, creates the roles and the Super Admin
public class DbInitializer : IDbInitializer
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _config;

    public DbInitializer(ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration config)
    {
        _context = context;
        _roleManager = roleManager;
        _userManager = userManager;
        _config = config;
    }

    public async Task InitializeAsync()
    {
        await _context.Database.MigrateAsync();

        foreach (var role in RoleConstants.BuiltIn)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                Check(await _roleManager.CreateAsync(new IdentityRole(role)));
        }

        var email = _config["SuperAdmin:Email"];
        var password = _config["SuperAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                FirstName = "Super",
                LastName = "Admin",
                UserName = "SuperAdmin",
                Email = email,
                EmailConfirmed = true
            };
            Check(await _userManager.CreateAsync(user, password));
        }

        if (!await _userManager.IsInRoleAsync(user, RoleConstants.SUPER_ADMIN_ROLE))
            Check(await _userManager.AddToRoleAsync(user, RoleConstants.SUPER_ADMIN_ROLE));

        // The Super Admin can never be locked out, not even by wrong password attempts
        Check(await _userManager.SetLockoutEnabledAsync(user, false));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
