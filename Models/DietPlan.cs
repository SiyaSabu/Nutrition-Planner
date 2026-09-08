namespace NutritionPlannerWeb.Models
{
    public class DietPlan
    {
        public string DayName { get; set; } = "";
        public List<Meal> Meals { get; set; } = new();
        public int TotalCalories { get; set; }
        public int TotalProtein { get; set; }
        public int TotalCarbs { get; set; }
        public int TotalFat { get; set; }
        public string TipOfTheDay { get; set; } = "";
    }

    public class Meal
    {
        public string Name { get; set; } = "";       // Breakfast, Lunch, Dinner, Snack
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fat { get; set; }
        public List<string> Items { get; set; } = new();
    }
}
