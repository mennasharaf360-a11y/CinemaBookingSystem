using System.Security.Cryptography;
using System.Text.Encodings.Web;
using CinemaBookingSystem.Repositories.IRepositories;
using CinemaBookingSystem.Utilities;
using CinemaBookingSystem.Models;
using CinemaBookingSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBookingSystem.Areas.Identity.Controllers
{
    [Area(AreaConstants.IDENTITY_AREA)]
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IEmailSender _emailSender;
        private readonly IRepository<ApplicationUserOTP> _otpRepository;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            IRepository<ApplicationUserOTP> otpRepository)
        {
            _emailSender = emailSender;
            _otpRepository = otpRepository;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterVM());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            // "@" is not allowed, so a user name can never look like someone's email
            if (model.UserName?.Contains('@') == true)
                ModelState.AddModelError(nameof(model.UserName), "The user name cannot contain @.");

            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName,
                Email = model.Email,
                Address = model.Address
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
                result = await _userManager.AddToRoleAsync(user, RoleConstants.CUSTOMER_ROLE);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            // Send the confirmation link
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action(nameof(Confirm), "Account",
                new { area = "Identity", id = user.Id, token }, Request.Scheme)!;

            await TrySendAsync(user.Email!, "Confirm your account",
                $"Please confirm your account by clicking <a href='{HtmlEncoder.Default.Encode(link)}'>here</a>.");

            TempData["success_notification"] = "Account created. Check your email to confirm it.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Confirm(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
                TempData["success_notification"] = "Your email is confirmed.";
            else
                TempData["error_notification"] = "This confirmation link is not valid.";

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginVM());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            var user = await FindAsync(model.UserNameOrEmail);
            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    user, model.Password, model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    // IsLocalUrl stops redirects to other websites
                    if (Url.IsLocalUrl(returnUrl))
                        return LocalRedirect(returnUrl);

                    var roles = await _userManager.GetRolesAsync(user);
                    var isStaff = roles.Any(r => RoleConstants.STAFF_ROLES.Split(',').Contains(r));

                    return RedirectToAction("Index", "Home", new { area = isStaff ? "Admin" : "" });
                }

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "This account is locked. Please try later or contact an administrator.");
                    return View(model);
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid user name / email or password.");
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgetPassword() => View(new ForgetPasswordVM());

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await FindAsync(model.UserNameOrEmail);
            if (user != null)
            {
                var since = DateTime.UtcNow.AddHours(-24);
                var sentToday = _otpRepository
                    .Get(e => e.ApplicationUserId == user.Id && e.CreateAt >= since)
                    .Count();

                if (sentToday < 5)
                {
                    var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

                    await _otpRepository.CreateAsync(new ApplicationUserOTP
                    {
                        OTP = otp,
                        ApplicationUserId = user.Id
                    });
                    await _otpRepository.CommitAsync();

                    await TrySendAsync(user.Email!, "Reset your password",
                        $"Use this code to reset your password: <b>{otp}</b> (valid for 10 minutes).");
                }
            }

            // TempData is an encrypted cookie, so the visitor cannot change the user id.
            // Same answer for unknown accounts, so nobody can find out who is registered.
            TempData["otp_user"] = user?.Id ?? "none";
            TempData.Remove("reset_token");
            return RedirectToAction(nameof(ValidateOTP));
        }

        [HttpGet]
        public IActionResult ValidateOTP()
        {
            if (TempData.Peek("otp_user") == null)
                return RedirectToAction(nameof(ForgetPassword));

            return View(new ValidateOTPVM());
        }

        [HttpPost]
        public async Task<IActionResult> ValidateOTP(ValidateOTPVM model)
        {
            var userId = TempData.Peek("otp_user")?.ToString();
            if (userId == null)
                return RedirectToAction(nameof(ForgetPassword));

            if (!ModelState.IsValid)
                return View(model);

            var now = DateTime.UtcNow;
            var otp = _otpRepository
                .Get(e => e.ApplicationUserId == userId && !e.IsUsed && e.ExpiredAt >= now)
                .OrderByDescending(e => e.CreateAt)
                .FirstOrDefault();

            if (otp != null && otp.Attempts < 5)
            {
                var correct = otp.OTP == model.OTP;
                if (correct)
                    otp.IsUsed = true;
                else
                    otp.Attempts++;
                await _otpRepository.CommitAsync();

                var user = correct ? await _userManager.FindByIdAsync(userId) : null;
                if (user != null)
                {
                    // Proof that the code was entered; ChangePassword refuses to work without it
                    TempData["reset_token"] = await _userManager.GeneratePasswordResetTokenAsync(user);
                    return RedirectToAction(nameof(ChangePassword));
                }
            }

            ModelState.AddModelError(nameof(model.OTP), "Invalid or expired code.");
            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (TempData.Peek("reset_token") == null)
                return RedirectToAction(nameof(ForgetPassword));

            return View(new ChangePasswordVM());
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
        {
            var token = TempData.Peek("reset_token")?.ToString();
            var userId = TempData.Peek("otp_user")?.ToString();
            if (token == null || userId == null)
                return RedirectToAction(nameof(ForgetPassword));

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            var result = await _userManager.ResetPasswordAsync(user, token, model.Password);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            TempData.Remove("reset_token");
            TempData.Remove("otp_user");
            TempData["success_notification"] = "Password changed. You can sign in now.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["success_notification"] = "Signed out successfully.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        private async Task<ApplicationUser?> FindAsync(string userNameOrEmail) =>
            await _userManager.FindByNameAsync(userNameOrEmail)
            ?? await _userManager.FindByEmailAsync(userNameOrEmail);

        private async Task TrySendAsync(string email, string subject, string body)
        {
            try
            {
                await _emailSender.SendEmailAsync(email, subject, body);
            }
            catch (System.Net.Mail.SmtpException)
            {
                TempData["error_notification"] = "The email could not be sent. Check the email settings.";
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
