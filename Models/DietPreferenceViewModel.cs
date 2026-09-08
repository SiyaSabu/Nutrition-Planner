namespace NutritionPlannerWeb.Models
{
    public class DietPreferenceViewModel
    {
        public string DietaryPreference { get; set; } = "None";
        public string HealthGoal { get; set; } = "Maintain";
        public string Allergies { get; set; } = "None";
        public int DailyCalorieTarget { get; set; } = 2000;
    }
}
