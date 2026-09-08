using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NutritionPlannerWeb.Data;
using NutritionPlannerWeb.Models;
using NutritionPlannerWeb.Services;
using System.Security.Claims;

namespace NutritionPlannerWeb.Controllers
{
    [Authorize]
    public class DietPlanController : Controller
    {
        private readonly AppDbContext _context;
        private readonly DietPlanService _dietService;

        public DietPlanController(AppDbContext context, DietPlanService dietService)
        {
            _context = context;
            _dietService = dietService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUser();
            if (user == null) return RedirectToAction("Login", "Account");

            // If preferences not set yet, show the preferences setup form
            bool needsSetup = string.IsNullOrEmpty(user.DietaryPreference) || user.DietaryPreference == "None"
                           && string.IsNullOrEmpty(user.HealthGoal);

            ViewBag.User = user;
            ViewBag.NeedsSetup = needsSetup;

            var plan = _dietService.GetDailyPlan(user);
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePreferences(DietPreferenceViewModel model)
        {
            var user = await GetCurrentUser();
            if (user == null) return RedirectToAction("Login", "Account");

            user.DietaryPreference  = model.DietaryPreference ?? "None";
            user.HealthGoal         = model.HealthGoal ?? "Maintain";
            user.Allergies          = model.Allergies ?? "None";
            user.DailyCalorieTarget = model.DailyCalorieTarget > 0 ? model.DailyCalorieTarget : 2000;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Diet preferences saved! Here's your updated meal plan.";
            return RedirectToAction("Index");
        }

        private async Task<User?> GetCurrentUser()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(idClaim)) return null;
            var user = await _context.Users.FindAsync(int.Parse(idClaim));
            if (user != null)
            {
                user.DietaryPreference ??= "None";
                user.HealthGoal        ??= "Maintain";
                user.Allergies         ??= "None";
                if (user.DailyCalorieTarget <= 0) user.DailyCalorieTarget = 2000;
            }
            return user;
        }
    }
}
