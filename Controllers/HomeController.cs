using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NutritionPlannerWeb.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<string> tips = new List<string>()
            {
                "Drink at least 2 liters of water daily.",
                "Eat more fruits and vegetables.",
                "Exercise for at least 30 minutes a day.",
                "Avoid excessive sugar intake.",
                "Maintain a balanced diet with protein, carbs, and fats.",
                "Get at least 7-8 hours of sleep every night."
            };

            Random rand = new Random();
            int index = rand.Next(tips.Count);

            ViewBag.HealthTip = tips[index];

            return View();
        }
    }
}