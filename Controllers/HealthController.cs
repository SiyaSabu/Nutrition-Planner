using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NutritionPlannerWeb.Controllers
{
    [Authorize]
    public class HealthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(int age, double weight, double height)
        {
            double bmr = 10 * weight + 6.25 * height - 5 * age + 5;

            double calories = bmr * 1.4;

            double protein = (calories * 0.20) / 4;
            double carbs = (calories * 0.50) / 4;
            double fat = (calories * 0.30) / 9;

            ViewBag.Calories = Math.Round(calories);
            ViewBag.Protein = Math.Round(protein);
            ViewBag.Carbs = Math.Round(carbs);
            ViewBag.Fat = Math.Round(fat);

            return View("Index");
        }
    }
}