using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NutritionPlannerWeb.Data;
using NutritionPlannerWeb.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace NutritionPlannerWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context) { _context = context; }

        // GET: Register
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.Error = "Username and password are required.";
                return View();
            }
            if (model.Password != model.ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }
            if (model.Password.Length < 6)
            {
                ViewBag.Error = "Password must be at least 6 characters.";
                return View();
            }
            if (await _context.Users.AnyAsync(u => u.Name == model.Name))
            {
                ViewBag.Error = "That username is already taken. Please choose another.";
                return View();
            }

            var user = new User
            {
                Name         = model.Name.Trim(),
                PasswordHash = HashPassword(model.Password),
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await SignInUser(user);

            TempData["SuccessMessage"] = $"Welcome, {user.Name}! Set up your diet preferences in the Diet Plan section.";
            return RedirectToAction("Index", "Home");
        }

        // GET: Login
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.Error = "Username and password are required.";
                return View();
            }

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == model.Name);

                if (user == null)
                {
                    ViewBag.Error = "No account found with that username.";
                    return View();
                }
                if (user.PasswordHash != HashPassword(model.Password))
                {
                    ViewBag.Error = "Incorrect password. Please try again.";
                    return View();
                }

                await SignInUser(user, model.RememberMe);
                TempData["SuccessMessage"] = $"Welcome back, {user.Name}!";

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Login error: {ex.Message}";
                return View();
            }
        }

        // POST: Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied() => View();

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToHexString(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }

        private async Task SignInUser(User user, bool isPersistent = false)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
            };
            var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = isPersistent });
        }
    }
}
