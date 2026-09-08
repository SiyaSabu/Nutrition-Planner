<div align="center">

# 🥗 NutritionPlannerWeb

**A web-based health and nutrition management application**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-ASP.NET_Core_MVC-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQLite](https://img.shields.io/badge/SQLite-EF_Core-003B57?style=for-the-badge&logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

*Calculate BMI · Plan daily nutrition · Search real-time food data*

</div>

---

## 📌 About

NutritionPlannerWeb is a lightweight, browser-based health companion that brings together three essential tools in one place — no sign-up, no installation, just open and use. Built with ASP.NET Core MVC on .NET 10 and powered by the free [Open Food Facts](https://world.openfoodfacts.org/) public API.

---

## ✨ Features

| Feature | Description |
|---|---|
| 🏋️ **BMI Calculator** | Compute Body Mass Index and classify into Underweight / Normal / Overweight / Obese |
| 🥦 **Daily Nutrition Calculator** | Estimate daily caloric needs and protein, carbs, and fat targets using the Mifflin-St Jeor formula |
| 🔍 **Food Nutrition Search** | Real-time lookup of any food's nutritional data (per 100g) via Open Food Facts API |
| 📊 **Interactive Chart** | Macronutrient bar chart rendered with Chart.js on the result page |
| 💡 **Health Tips** | Random wellness tip displayed on the home page on every load |

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| Database | SQLite via Entity Framework Core 10.0.4 |
| ORM | Entity Framework Core |
| Frontend | Bootstrap 5, jQuery, Chart.js (CDN) |
| External API | Open Food Facts |
| Dev Tools | Visual Studio Code, launch.json configured |

---

## 📁 Project Structure

```
NutritionPlannerWeb/
├── Controllers/
│   ├── HomeController.cs         # Home page + random health tip
│   ├── BMIController.cs          # BMI calculation logic
│   ├── HealthController.cs       # Daily nutrition calculation logic
│   └── NutritionController.cs   # Food search + API delegation
├── Models/
│   ├── NutritionItem.cs          # Food data model (transient, from API)
│   ├── User.cs                   # User model (stored in SQLite)
│   └── ErrorViewModel.cs
├── Views/
│   ├── Home/Index.cshtml         # Landing page with feature cards
│   ├── BMI/Index.cshtml          # BMI input + result
│   ├── Health/Index.cshtml       # Daily nutrition input + result
│   ├── Nutrition/Index.cshtml    # Food search input
│   ├── Nutrition/Result.cshtml   # Nutrition data + Chart.js chart
│   └── Shared/_Layout.cshtml     # Navbar, footer, shared layout
├── Services/
│   └── NutritionService.cs       # HTTP client for Open Food Facts API
├── Data/
│   └── AppDbContext.cs           # EF Core DbContext (SQLite)
├── wwwroot/                      # Static assets (Bootstrap, jQuery, CSS, JS)
├── Program.cs                    # App entry point + middleware + DI setup
├── appsettings.json              # Logging and connection string config
└── NutritionPlannerWeb.csproj   # Project file with NuGet references
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- Visual Studio Code or Visual Studio 2022+
- Internet connection (for Open Food Facts API)

### Installation & Run

```bash
# 1. Clone the repository
git clone https://github.com/your-username/NutritionPlannerWeb.git

# 2. Navigate into the project folder
cd NutritionPlannerWeb

# 3. Restore NuGet packages
dotnet restore

# 4. Apply EF Core migrations (creates nutrition.db)
dotnet ef database update

# 5. Run the application
dotnet run
```

Then open your browser and go to:
```
https://localhost:5001
```

### VS Code Debugging

A `.vscode/launch.json` is included. Simply open the project in VS Code and press **F5** to launch with the debugger attached.

---

## 🧮 Formulas

**BMI**
```
BMI = weight (kg) / (height (m))²
```

**BMI Classification**

| BMI Range | Category |
|---|---|
| < 18.5 | 🔵 Underweight |
| 18.5 – 24.9 | 🟢 Normal |
| 25.0 – 29.9 | 🟡 Overweight |
| ≥ 30.0 | 🔴 Obese |

**Daily Nutrition (Mifflin-St Jeor)**
```
BMR            = (10 × weight) + (6.25 × height) − (5 × age) + 5
Total Calories = BMR × 1.4  (light activity)
Protein        = (Calories × 20%) / 4  kcal/g
Carbohydrates  = (Calories × 50%) / 4  kcal/g
Fat            = (Calories × 30%) / 9  kcal/g
```

---

## 🌐 API Integration

This project uses the **Open Food Facts** open-source food database — no API key required.

```
GET https://world.openfoodfacts.org/cgi/search.pl?search_terms={foodName}&search_simple=1&json=1
```

Parsed fields per product:
- `energy-kcal_100g` → Calories
- `proteins_100g` → Protein
- `carbohydrates_100g` → Carbohydrates
- `fat_100g` → Fat

---

## 📦 NuGet Dependencies

| Package | Version | Purpose |
|---|---|---|
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.4 | SQLite database provider |
| Microsoft.EntityFrameworkCore.Tools | 10.0.4 | EF Core CLI migration tools |

---

## ⚠️ Known Limitations

- BMR formula uses the male constant only (`+5`); gender selection not yet implemented
- Activity multiplier is fixed at `1.4` (light activity); no user selection
- Nutritional values are per 100g; no serving size adjustment
- User model and database exist but no profile UI is implemented
- No user authentication or login system

---

## 🔮 Future Improvements

- [ ] Add ASP.NET Core Identity for user authentication and profiles
- [ ] Add gender selection with female BMR formula support (`−161`)
- [ ] Allow activity level selection (Sedentary → Extra Active)
- [ ] Add serving size input for adjusted nutritional totals
- [ ] Build a daily food log and intake tracker
- [ ] Add BMI history tracking with a trend line chart
- [ ] Extend food data to include fiber, sugar, sodium, and vitamins
- [ ] Add retry logic and caching for API responses
- [ ] Support imperial units (lbs / inches)

---

## 🙏 Acknowledgements

- [Open Food Facts](https://world.openfoodfacts.org/) — open-source food and nutrition database
- [Bootstrap 5](https://getbootstrap.com/) — responsive CSS framework
- [Chart.js](https://www.chartjs.org/) — interactive bar chart for macronutrients
- [Microsoft ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/) — web framework

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

<div align="center">
Made with ❤️ using ASP.NET Core MVC
</div>
