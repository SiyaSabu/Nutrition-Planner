using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NutritionPlannerWeb.Controllers
{
    [Authorize]
    public class BMIController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(double weight, double height)
        {
            double heightMeters = height / 100;
            double bmi = weight / (heightMeters * heightMeters);
            
            string category;

            if (bmi < 18.5)
                category = "Underweight";
            else if (bmi < 25)
                category = "Normal";
            else if (bmi < 30)
                category = "Overweight";
            else
                category = "Obese";

            ViewBag.BMI = bmi;
            ViewBag.Category = category;

            return View("Index");
        }
    }
}