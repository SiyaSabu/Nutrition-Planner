using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutritionPlannerWeb.Services;
using System.Threading.Tasks;

namespace NutritionPlannerWeb.Controllers
{
    [Authorize]
    public class NutritionController : Controller
    {
        private readonly NutritionService _nutritionService;

        public NutritionController(NutritionService nutritionService)
        {
            _nutritionService = nutritionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(string foodName)
        {
            var result = await _nutritionService.GetFoodData(foodName);

            if (result == null)
            {
                ViewBag.Error = "Unable to fetch nutrition data. Try another food.";
                return View("Index");
            }

            result.Name = foodName;
            return View("Result", result);
        }
    }
}