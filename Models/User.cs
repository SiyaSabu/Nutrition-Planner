using System.ComponentModel.DataAnnotations;

namespace NutritionPlannerWeb.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        public double Height { get; set; }
        public double Weight { get; set; }

        public string? DietaryPreference { get; set; } = "None";
        public string? HealthGoal { get; set; } = "Maintain";
        public string? Allergies { get; set; } = "None";
        public int DailyCalorieTarget { get; set; } = 2000;
    }
}
