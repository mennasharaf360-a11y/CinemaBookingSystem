using CinemaBookingSystem.Data;
using CinemaBookingSystem.Repositories;
using CinemaBookingSystem.Repositories.IRepositories;
using CinemaBookingSystem.Utilities;
using CinemaBookingSystem.Models;
using CinemaBookingSystem.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CinemaTicket
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Every POST must carry a valid anti-forgery token
            builder.Services.AddControllersWithViews(o =>
                    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

            builder.Services.AddDbContext<CinemaBookingSystem.Data.ApplicationDbContext>(o =>
                    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            builder.Services.AddTransient<IEmailSender, EmailSender>();
            builder.Services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            builder.Services.AddScoped<IDbInitializer, DbInitializer>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
                {
                    o.User.RequireUniqueEmail = true;
                    o.Password.RequiredLength = 8;
                    o.SignIn.RequireConfirmedEmail = false;
                    o.Lockout.MaxFailedAccessAttempts = 5;
                    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(o =>
            {
                o.LoginPath = "/Identity/Account/Login";
                o.LogoutPath = "/Identity/Account/Logout";
                o.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            // Locking a user or changing their role takes effect on their next request
            builder.Services.Configure<SecurityStampValidatorOptions>(o =>
                    o.ValidationInterval = TimeSpan.Zero);

            // Secure by default: everything needs a signed-in user unless marked [AllowAnonymous]
            builder.Services.AddAuthorization(o =>
                    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            // Serves images uploaded while the app is running
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets().AllowAnonymous();
            app.MapControllerRoute(
              name: "areas",
              pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
             .WithStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            using (var scope = app.Services.CreateScope())
            {
                await scope.ServiceProvider.GetRequiredService<IDbInitializer>().InitializeAsync();
            }

            app.Run();
        }
    }
}
