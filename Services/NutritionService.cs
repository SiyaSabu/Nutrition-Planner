using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using NutritionPlannerWeb.Models;

namespace NutritionPlannerWeb.Services
{
    public class NutritionService
    {
        private readonly HttpClient _httpClient;

        public NutritionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<NutritionItem?> GetFoodData(string foodName)
        {
            try
            {
                var url = $"https://world.openfoodfacts.org/cgi/search.pl?search_terms={foodName}&search_simple=1&json=1";

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                var jsonString = await response.Content.ReadAsStringAsync();
                var json = JsonDocument.Parse(jsonString);

                var products = json.RootElement.GetProperty("products");

                foreach (var product in products.EnumerateArray())
                {
                    if (!product.TryGetProperty("nutriments", out var nutriments))
                        continue;

                    double calories = nutriments.TryGetProperty("energy-kcal_100g", out var cal) ? cal.GetDouble() : 0;
                    double protein = nutriments.TryGetProperty("proteins_100g", out var pro) ? pro.GetDouble() : 0;
                    double carbs = nutriments.TryGetProperty("carbohydrates_100g", out var carb) ? carb.GetDouble() : 0;
                    double fat = nutriments.TryGetProperty("fat_100g", out var fatVal) ? fatVal.GetDouble() : 0;

                    if (calories > 0 || protein > 0 || carbs > 0 || fat > 0)
                    {
                        string name = foodName;

                        if (product.TryGetProperty("product_name_en", out var nameEn))
                            name = nameEn.GetString() ?? foodName;

                        return new NutritionItem
                        {
                            Name = name,
                            Calories = calories,
                            Protein = protein,
                            Carbs = carbs,
                            Fat = fat
                        };
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}