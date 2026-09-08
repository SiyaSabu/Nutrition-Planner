NutritionPlannerWeb

A web-based health and nutrition management application built with ASP.NET Core MVC (.NET 10). It provides users with three core health tools — a BMI Calculator, a Daily Nutrition Calculator, and a real-time Food Nutrition Search — all in one lightweight, browser-based interface.

Features
BMI Calculator — Enter weight and height to calculate Body Mass Index and get a health category (Underweight, Normal, Overweight, Obese)
Daily Nutrition Calculator — Enter age, weight, and height to get recommended daily caloric intake and macronutrient breakdown (protein, carbs, fat)
Food Nutrition Search — Search any food by name and get real-time nutritional data (calories, protein, carbs, fat per 100g) powered by the Open Food Facts API
Interactive Nutrition Chart — Macronutrient results rendered as a bar chart using Chart.js
Random Health Tip — A rotating wellness tip displayed on the home page on every load
Tech Stack
Layer	Technology
Framework	ASP.NET Core MVC (.NET 10)
Language	C#
Database	SQLite via Entity Framework Core 10.0.4
Frontend	Bootstrap 5, jQuery, Chart.js
External API	Open Food Facts
IDE	Visual Studio Code
Project Structure
NutritionPlannerWeb/
├── Controllers/
│   ├── HomeController.cs        # Home page + health tip
│   ├── BMIController.cs         # BMI calculation
│   ├── HealthController.cs      # Daily nutrition calculation
│   └── NutritionController.cs  # Food nutrition search
├── Models/
│   ├── NutritionItem.cs         # Food data model (transient)
│   ├── User.cs                  # User data model (DB)
│   └── ErrorViewModel.cs
├── Views/
│   ├── Home/Index.cshtml
│   ├── BMI/Index.cshtml
│   ├── Health/Index.cshtml
│   ├── Nutrition/Index.cshtml
│   ├── Nutrition/Result.cshtml
│   └── Shared/_Layout.cshtml
├── Services/
│   └── NutritionService.cs      # Open Food Facts API integration
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext (SQLite)
├── wwwroot/                     # Static assets (Bootstrap, jQuery)
├── Program.cs                   # App entry point + service config
├── appsettings.json
└── NutritionPlannerWeb.csproj
Prerequisites
.NET 10 SDK
Visual Studio Code or Visual Studio 2022+
Internet connection (required for Open Food Facts API calls)
Getting Started
Clone or unzip the project folder
Navigate to the project directory
bash
   cd NutritionPlannerWeb
Restore dependencies
bash
   dotnet restore
Apply database migrations (creates nutrition.db)
bash
   dotnet ef database update
Run the application
bash
   dotnet run
Open your browser and navigate to:
   https://localhost:5001
NuGet Packages
Package	Version	Purpose
Microsoft.EntityFrameworkCore.Sqlite	10.0.4	SQLite database provider
Microsoft.EntityFrameworkCore.Tools	10.0.4	EF Core CLI migrations
API Integration

This project uses the Open Food Facts public API to fetch nutritional data.

Endpoint: https://world.openfoodfacts.org/cgi/search.pl?search_terms={foodName}&search_simple=1&json=1
No API key required
Data returned per 100g: calories (kcal), protein (g), carbohydrates (g), fat (g)
Formulas Used

BMI Calculator

BMI = weight (kg) / (height (m))²

Daily Nutrition — BMR (Mifflin-St Jeor)

BMR = (10 × weight) + (6.25 × height) − (5 × age) + 5
Total Daily Calories = BMR × 1.4
Protein  = (Calories × 20%) / 4
Carbs    = (Calories × 50%) / 4
Fat      = (Calories × 30%) / 9
BMI Classification
BMI Range	Category
Below 18.5	Underweight
18.5 – 24.9	Normal
25.0 – 29.9	Overweight
30.0 and above	Obese
VS Code Debugging

A launch.json is included in .vscode/ for running and debugging the app directly from VS Code. Open the project folder in VS Code and press F5 to start.

Known Limitations
BMR formula currently uses the male constant only (+5); gender selection not yet implemented
Activity multiplier is fixed at 1.4 (light activity); no user selection available
Nutritional values are per 100g; serving size adjustment not yet supported
User model and database are set up but no UI exists for user profile management
No authentication or user login implemented
Future Improvements
Add ASP.NET Core Identity for user authentication and profiles
Add gender selection and female BMR formula support
Allow activity level selection for more accurate TDEE
Add serving size input for adjusted nutritional totals
Build a food log feature for tracking daily intake
Add BMI history tracking with trend chart
Extend nutritional data to include fiber, sugar, sodium, and vitamins
License

This project was developed as an academic project. All third-party libraries and APIs used are open-source and free to use.

Acknowledgements
Open Food Facts — open-source food database
Bootstrap 5 — responsive UI framework
Chart.js — nutrition bar chart
Microsoft ASP.NET Core — web framework
