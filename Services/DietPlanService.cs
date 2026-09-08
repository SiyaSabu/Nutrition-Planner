using NutritionPlannerWeb.Models;

namespace NutritionPlannerWeb.Services
{
    public class DietPlanService
    {
        // Returns a daily plan that rotates based on day-of-year so it changes every day
        public DietPlan GetDailyPlan(User user)
        {
            int dayIndex = DateTime.Today.DayOfYear; // rotates 0-364
            string pref = user.DietaryPreference ?? "None";
            string goal = user.HealthGoal ?? "Maintain";
            int calTarget = user.DailyCalorieTarget > 0 ? user.DailyCalorieTarget : 2000;
            string[] allergies = (user.Allergies ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(a => !a.Equals("None", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            var allPlans = GetAllPlans(pref, goal, allergies);
            var plan = allPlans[dayIndex % allPlans.Count];

            // Scale calories to user target
            double scale = calTarget / (double)plan.TotalCalories;
            foreach (var meal in plan.Meals)
            {
                meal.Calories = (int)(meal.Calories * scale);
                meal.Protein  = (int)(meal.Protein  * scale);
                meal.Carbs    = (int)(meal.Carbs    * scale);
                meal.Fat      = (int)(meal.Fat      * scale);
            }
            plan.TotalCalories = plan.Meals.Sum(m => m.Calories);
            plan.TotalProtein  = plan.Meals.Sum(m => m.Protein);
            plan.TotalCarbs    = plan.Meals.Sum(m => m.Carbs);
            plan.TotalFat      = plan.Meals.Sum(m => m.Fat);
            plan.DayName       = DateTime.Today.ToString("dddd, MMMM d");

            return plan;
        }

        private List<DietPlan> GetAllPlans(string pref, string goal, string[] allergies)
        {
            bool isVegan = pref == "Vegan";
            bool isVeg   = pref == "Vegetarian" || isVegan;
            bool isKeto  = pref == "Keto";
            bool isPaleo = pref == "Paleo";
            bool noDairy = allergies.Contains("Dairy", StringComparer.OrdinalIgnoreCase) || isVegan;
            bool noNuts  = allergies.Contains("Nuts",  StringComparer.OrdinalIgnoreCase);
            bool noGluten= allergies.Contains("Gluten",StringComparer.OrdinalIgnoreCase);

            string milkStr  = noDairy ? "oat milk"    : "low-fat milk";
            string cheeseStr= noDairy ? "vegan cheese" : "cottage cheese";
            string yogurtStr= noDairy ? "coconut yogurt" : "Greek yogurt";
            string nutsStr  = noNuts  ? "pumpkin seeds" : "almonds";
            string breadStr = noGluten? "gluten-free toast" : "whole wheat toast";
            string grainStr = noGluten? "quinoa"       : "brown rice";
            string wrapStr  = noGluten? "lettuce wrap" : "whole wheat wrap";
            string pastaStr = noGluten? "zucchini noodles" : "whole wheat pasta";

            var plans = new List<DietPlan>();

            if (isKeto)
            {
                plans.AddRange(new[] {
                    MakePlan("Keto Day A", goal,
                        MakeMeal("Breakfast","Eggs & Avocado Bowl","High-fat low-carb start",480,28,6,38,
                            new[]{"3 scrambled eggs","1 avocado","2 strips bacon","Black coffee"}),
                        MakeMeal("Lunch","Chicken Caesar Salad (no croutons)","Protein-rich keto lunch",520,42,5,36,
                            new[]{"Grilled chicken breast","Romaine lettuce","Parmesan","Caesar dressing","Olive oil"}),
                        MakeMeal("Snack","Cheese & Nuts Plate","Keto-friendly snack",300,14,4,26,
                            new[]{$"Hard cheese cubes",noNuts?"pumpkin seeds":"mixed nuts","Celery sticks"}),
                        MakeMeal("Dinner","Salmon with Asparagus","Omega-3 rich keto dinner",600,46,8,42,
                            new[]{"Baked salmon fillet","Steamed asparagus","Butter sauce","Lemon"}),
                        "Keto tip: Stay under 20g net carbs. Drink plenty of water and electrolytes."),

                    MakePlan("Keto Day B", goal,
                        MakeMeal("Breakfast","Bulletproof Coffee & Egg Muffins","Fat-fuelled morning",450,22,4,38,
                            new[]{"Bulletproof coffee (butter+MCT)","3 egg muffins with spinach","Bacon bits"}),
                        MakeMeal("Lunch","Zucchini Noodle Bolognese","Low-carb pasta fix",540,38,10,36,
                            new[]{"Ground beef","Zucchini noodles","Tomato sauce (low-sugar)","Parmesan"}),
                        MakeMeal("Snack","Smoked Salmon Bites","Omega-3 snack",250,18,2,18,
                            new[]{"Smoked salmon","Cream cheese","Cucumber slices"}),
                        MakeMeal("Dinner","Ribeye Steak & Broccoli","Classic keto dinner",700,52,8,50,
                            new[]{"Ribeye steak","Roasted broccoli","Herb butter","Sea salt"}),
                        "Keto tip: Track your macros — aim for 70% fat, 25% protein, 5% carbs."),

                    MakePlan("Keto Day C", goal,
                        MakeMeal("Breakfast","Keto Pancakes","Almond flour pancakes",400,18,8,32,
                            new[]{"Almond flour pancakes","Sugar-free syrup","Butter","Berries (small portion)"}),
                        MakeMeal("Lunch","Tuna Stuffed Avocado","Quick keto lunch",480,34,5,34,
                            new[]{"Canned tuna","2 avocados","Mayo","Lemon juice","Capers"}),
                        MakeMeal("Snack","Devilled Eggs","Protein snack",200,12,2,16,
                            new[]{"4 hard-boiled eggs","Mayo","Paprika","Mustard"}),
                        MakeMeal("Dinner","Pork Belly & Cauliflower Rice","Rich keto dinner",680,44,10,52,
                            new[]{"Crispy pork belly","Cauliflower rice","Stir-fry vegetables","Soy sauce (low-sodium)"}),
                        "Keto tip: Cauliflower is your best friend — rice, mash, or pizza base!"),

                    MakePlan("Keto Day D", goal,
                        MakeMeal("Breakfast","Greek Yogurt Keto Bowl","Protein-rich morning",380,24,8,28,
                            new[]{$"Full-fat {yogurtStr}","Walnuts","Chia seeds","Cinnamon","Few raspberries"}),
                        MakeMeal("Lunch","Bunless Burger","Classic keto favourite",580,40,6,44,
                            new[]{"Beef patty","Lettuce bun","Cheese","Bacon","Avocado","Tomato"}),
                        MakeMeal("Snack","Macadamia Nuts","High-fat keto snack",300,4,4,30,
                            new[]{noNuts?"Olives":"Macadamia nuts","String cheese","Pickles"}),
                        MakeMeal("Dinner","Lamb Chops & Roasted Veg","Mediterranean keto",640,48,10,46,
                            new[]{"Lamb chops","Roasted zucchini","Bell peppers","Olive oil","Garlic"}),
                        "Keto tip: Add MCT oil to coffee or smoothies for extra ketone production."),

                    MakePlan("Keto Day E", goal,
                        MakeMeal("Breakfast","Smoked Salmon Omelette","Luxurious keto breakfast",460,32,4,34,
                            new[]{"3-egg omelette","Smoked salmon","Cream cheese","Dill","Capers"}),
                        MakeMeal("Lunch","Chicken Thigh Salad","Fatty cut keto lunch",510,36,7,36,
                            new[]{"Crispy chicken thighs","Mixed greens","Avocado","Feta","Olive oil dressing"}),
                        MakeMeal("Snack","Beef Jerky & Cheese","On-the-go keto",240,20,4,16,
                            new[]{"Low-sugar beef jerky","Cheese slices","Pickles"}),
                        MakeMeal("Dinner","Shrimp Stir-Fry","Quick keto dinner",580,42,8,40,
                            new[]{"Large shrimp","Bok choy","Mushrooms","Coconut aminos","Sesame oil"}),
                        "Keto tip: Intermittent fasting pairs well with keto — try 16:8 window."),

                    MakePlan("Keto Day F", goal,
                        MakeMeal("Breakfast","Chia Pudding","Keto overnight breakfast",360,14,10,28,
                            new[]{$"Chia seeds with {milkStr}","Coconut cream","Vanilla","Berries (few)"}),
                        MakeMeal("Lunch","Stuffed Bell Peppers","Keto comfort food",520,38,12,36,
                            new[]{"Ground turkey","Bell peppers","Cauliflower rice","Cheese","Spices"}),
                        MakeMeal("Snack","Fat Bombs","High-fat keto snack",280,4,2,28,
                            new[]{"Coconut oil fat bombs","Dark chocolate (85%+)"}),
                        MakeMeal("Dinner","Duck Breast & Green Beans","Elegant keto dinner",620,44,8,46,
                            new[]{"Duck breast","Green beans","Mushroom cream sauce","Butter"}),
                        "Keto tip: Dark chocolate (85%+) is keto-friendly in small amounts."),

                    MakePlan("Keto Day G", goal,
                        MakeMeal("Breakfast","Avocado Egg Toast (keto bread)","Keto bread alternative",420,20,8,34,
                            new[]{"Keto bread (almond/coconut flour)","Poached egg","Sliced avocado","Chili flakes"}),
                        MakeMeal("Lunch","Cobb Salad","Classic American keto",560,40,6,40,
                            new[]{"Grilled chicken","Bacon","Hard-boiled egg","Avocado","Blue cheese","Ranch dressing"}),
                        MakeMeal("Snack","Olives & Salami","Mediterranean snack",260,10,4,22,
                            new[]{"Mixed olives","Salami slices","Mozzarella balls"}),
                        MakeMeal("Dinner","Garlic Butter Cod","Light keto fish dinner",560,46,6,38,
                            new[]{"Cod fillet","Garlic butter","Spinach","Lemon","Capers"}),
                        "Keto tip: Eat 7+ cups of vegetables daily to get fibre and micronutrients.")
                });
            }
            else if (isPaleo)
            {
                plans.AddRange(new[] {
                    MakePlan("Paleo Day A", goal,
                        MakeMeal("Breakfast","Sweet Potato & Egg Hash","Paleo power breakfast",440,24,44,16,
                            new[]{"Sweet potato cubes","Scrambled eggs","Bell peppers","Onion","Coconut oil"}),
                        MakeMeal("Lunch","Grilled Chicken & Veggie Bowl","Clean paleo lunch",520,42,32,18,
                            new[]{"Grilled chicken","Roasted sweet potato","Broccoli","Avocado","Olive oil"}),
                        MakeMeal("Snack","Apple & Nut Butter","Natural paleo snack",280,6,32,14,
                            new[]{noNuts?"Apple & sunflower seed butter":"Apple & almond butter","Cinnamon"}),
                        MakeMeal("Dinner","Beef Stir-Fry","Paleo-style stir fry",580,44,28,28,
                            new[]{"Grass-fed beef strips","Bok choy","Broccoli","Coconut aminos","Ginger","Garlic"}),
                        "Paleo tip: Eat like a hunter-gatherer — if it didn't exist 10,000 years ago, skip it."),

                    MakePlan("Paleo Day B", goal,
                        MakeMeal("Breakfast","Berry & Coconut Smoothie Bowl","Tropical paleo bowl",400,12,52,14,
                            new[]{"Banana","Mixed berries","Coconut milk","Chia seeds","Unsweetened coconut flakes"}),
                        MakeMeal("Lunch","Salmon Avocado Salad","Omega-3 paleo lunch",540,38,18,34,
                            new[]{"Pan-seared salmon","Mixed greens","Avocado","Cherry tomatoes","Lemon dressing"}),
                        MakeMeal("Snack","Biltong / Jerky","Protein-rich paleo snack",200,22,4,10,
                            new[]{"Grass-fed beef biltong","Cucumber slices"}),
                        MakeMeal("Dinner","Lamb Stew","Hearty paleo comfort food",620,46,30,32,
                            new[]{"Lamb chunks","Sweet potato","Carrots","Parsnip","Bone broth","Rosemary"}),
                        "Paleo tip: Bone broth is a paleo superfood — great for gut health and joints."),

                    MakePlan("Paleo Day C", goal,
                        MakeMeal("Breakfast","Avocado Egg Cups","Simple paleo breakfast",380,22,8,30,
                            new[]{"Avocado halves with baked egg","Salsa","Lime juice","Cilantro"}),
                        MakeMeal("Lunch","Turkey Lettuce Wraps","Light paleo lunch",460,38,18,22,
                            new[]{"Ground turkey","Lettuce cups","Mango salsa","Avocado","Lime"}),
                        MakeMeal("Snack","Mixed Berries & Coconut","Antioxidant snack",200,4,28,8,
                            new[]{noNuts?"Berries & seeds":"Berries, coconut chips, cashews","Honey drizzle"}),
                        MakeMeal("Dinner","Herb Roast Chicken","Classic Sunday paleo",580,50,24,28,
                            new[]{"Whole chicken leg","Roasted root vegetables","Fresh herbs","Olive oil"}),
                        "Paleo tip: Choose grass-fed meat and wild-caught fish whenever possible."),

                    MakePlan("Paleo Day D", goal,
                        MakeMeal("Breakfast","Paleo Banana Pancakes","2-ingredient paleo pancakes",360,14,48,10,
                            new[]{"Banana + egg pancakes","Fresh berries","Honey","Coconut oil for frying"}),
                        MakeMeal("Lunch","Tuna Stuffed Sweet Potato","Filling paleo lunch",520,36,42,14,
                            new[]{"Baked sweet potato","Canned tuna","Avocado","Lemon","Red onion"}),
                        MakeMeal("Snack","Guacamole & Veggie Sticks","Creamy paleo dip",240,4,14,18,
                            new[]{"Homemade guacamole","Carrot sticks","Cucumber","Bell pepper strips"}),
                        MakeMeal("Dinner","Pork Tenderloin & Roasted Veg","Lean paleo dinner",560,48,26,22,
                            new[]{"Pork tenderloin","Roasted butternut squash","Brussels sprouts","Apple cider vinegar glaze"}),
                        "Paleo tip: Sweet potatoes are your primary carb source on paleo — embrace them!"),

                    MakePlan("Paleo Day E", goal,
                        MakeMeal("Breakfast","Smoked Salmon & Eggs","Deli-style paleo breakfast",420,32,4,30,
                            new[]{"Smoked salmon","Poached eggs","Sliced avocado","Capers","Lemon"}),
                        MakeMeal("Lunch","Chicken & Mango Salad","Tropical paleo salad",480,36,32,16,
                            new[]{"Grilled chicken","Mango chunks","Spinach","Red onion","Lime vinaigrette"}),
                        MakeMeal("Snack","Coconut Date Balls","Natural energy snack",260,4,34,12,
                            new[]{noNuts?"Dates & seeds balls":"Date & almond energy balls","Unsweetened coconut coating"}),
                        MakeMeal("Dinner","Shrimp & Cauliflower Grits","Southern-style paleo",540,40,28,22,
                            new[]{"Cajun shrimp","Cauliflower grits","Bell peppers","Ghee","Spices"}),
                        "Paleo tip: Cook with ghee, coconut oil, avocado oil — all paleo-approved fats."),

                    MakePlan("Paleo Day F", goal,
                        MakeMeal("Breakfast","Veggie Omelette","Protein-packed morning",400,26,12,28,
                            new[]{"3-egg omelette","Spinach","Mushrooms","Tomato","Avocado","Coconut oil"}),
                        MakeMeal("Lunch","Grass-Fed Beef Burger (lettuce bun)","Paleo burger fix",560,42,14,36,
                            new[]{"Grass-fed beef patty","Lettuce wrap","Tomato","Red onion","Avocado","Mustard"}),
                        MakeMeal("Snack","Fruit & Seed Mix","Quick paleo snack",220,6,26,10,
                            new[]{noNuts?"Fruit & seed mix":"Trail mix (fruit, seeds, nuts — no peanuts)","Dried mango"}),
                        MakeMeal("Dinner","Baked Cod & Roasted Veg","Light paleo dinner",520,44,26,18,
                            new[]{"Baked cod","Roasted zucchini & tomatoes","Olive oil","Fresh basil","Lemon"}),
                        "Paleo tip: Avoid peanuts — they're legumes, not nuts, so not paleo-approved."),

                    MakePlan("Paleo Day G", goal,
                        MakeMeal("Breakfast","Coconut Chia Pudding","Make-ahead paleo breakfast",360,10,38,18,
                            new[]{"Chia seeds","Coconut milk","Vanilla","Kiwi","Mango"}),
                        MakeMeal("Lunch","Duck & Sweet Potato Bowl","Rich paleo bowl",580,40,36,26,
                            new[]{"Duck leg","Roasted sweet potato","Wilted spinach","Pomegranate seeds","Balsamic glaze"}),
                        MakeMeal("Snack","Celery & Nut Butter","Crunchy paleo snack",220,6,10,16,
                            new[]{noNuts?"Celery & tahini":"Celery & almond butter","Raisins"}),
                        MakeMeal("Dinner","Venison / Beef Steak & Veg","Hunter's paleo dinner",620,52,20,30,
                            new[]{"Venison or beef steak","Roasted asparagus","Mushroom sauce (no cream)","Herbs"}),
                        "Paleo tip: Focus on food quality over quantity. Organic and pasture-raised is best.")
                });
            }
            else if (isVegan)
            {
                plans.AddRange(new[] {
                    MakePlan("Vegan Day A", goal,
                        MakeMeal("Breakfast","Overnight Oats","Easy vegan morning",400,14,62,8,
                            new[]{$"Oats with {milkStr}","Chia seeds","Banana","Maple syrup",noNuts?"Sunflower seeds":"Walnuts"}),
                        MakeMeal("Lunch","Buddha Bowl","Rainbow vegan bowl",520,22,68,14,
                            new[]{$"{grainStr}","Roasted chickpeas","Avocado","Cucumber","Carrot","Tahini dressing"}),
                        MakeMeal("Snack","Hummus & Veggie Sticks","Protein-rich snack",240,10,28,8,
                            new[]{"Hummus","Carrot sticks","Cucumber","Bell pepper"}),
                        MakeMeal("Dinner","Lentil Dhal","Comforting vegan curry",560,26,72,12,
                            new[]{"Red lentils","Coconut milk","Tomatoes","Spinach","Spices",breadStr}),
                        "Vegan tip: Combine grains and legumes at meals to get all essential amino acids."),

                    MakePlan("Vegan Day B", goal,
                        MakeMeal("Breakfast","Acai Smoothie Bowl","Antioxidant-rich bowl",380,12,58,10,
                            new[]{"Acai","Banana","Berries","Granola",noNuts?"Hemp seeds":"Almonds","Coconut flakes"}),
                        MakeMeal("Lunch","Chickpea Wrap","Protein-packed vegan lunch",500,20,64,12,
                            new[]{$"Roasted chickpeas",wrapStr,"Avocado","Lettuce","Tomato","Tahini"}),
                        MakeMeal("Snack","Apple & Nut Butter","Natural energy snack",260,6,32,12,
                            new[]{noNuts?"Apple & sunflower butter":"Apple & peanut butter","Cinnamon"}),
                        MakeMeal("Dinner","Tofu Stir-Fry","Asian vegan favourite",540,28,60,14,
                            new[]{$"Crispy tofu",grainStr,"Broccoli","Bell pepper","Soy sauce","Sesame oil","Ginger"}),
                        "Vegan tip: Nutritional yeast is a great source of B12 and adds a cheesy flavour."),

                    MakePlan("Vegan Day C", goal,
                        MakeMeal("Breakfast","Green Smoothie & Toast","Energising vegan start",360,14,54,8,
                            new[]{"Spinach + banana + mango smoothie",$"Avocado on {breadStr}","Hemp seeds"}),
                        MakeMeal("Lunch","Quinoa Salad","Complete protein salad",480,18,58,14,
                            new[]{"Quinoa","Black beans","Corn","Cherry tomatoes","Red onion","Lime vinaigrette"}),
                        MakeMeal("Snack","Edamame","Simple protein snack",200,14,16,6,
                            new[]{"Steamed edamame","Sea salt","Chili flakes"}),
                        MakeMeal("Dinner","Vegan Curry","Rich coconut curry",560,20,68,16,
                            new[]{"Chickpeas & sweet potato","Coconut milk","Tomato sauce","Spices",$"{grainStr}"}),
                        "Vegan tip: Include iron-rich foods like lentils and spinach with vitamin C for better absorption."),

                    MakePlan("Vegan Day D", goal,
                        MakeMeal("Breakfast","Vegan Pancakes","Fluffy vegan pancakes",420,10,68,10,
                            new[]{$"Pancakes made with {milkStr} & flaxseed","Maple syrup","Fresh berries","Coconut yogurt"}),
                        MakeMeal("Lunch","Lentil Soup","Hearty vegan soup",460,24,60,8,
                            new[]{"Red lentil soup","Carrots","Celery","Cumin","Turmeric",breadStr}),
                        MakeMeal("Snack","Trail Mix","Energy-dense snack",280,8,30,14,
                            new[]{noNuts?"Seed & dried fruit mix":"Trail mix (nuts, seeds, dried fruit)","Dark chocolate chips"}),
                        MakeMeal("Dinner","Mushroom Risotto","Creamy vegan comfort",540,16,74,12,
                            new[]{"Arborio rice","Mixed mushrooms","Vegan butter","Nutritional yeast","White wine","Thyme"}),
                        "Vegan tip: Mushrooms (especially shiitake) provide Vitamin D when sun-dried."),

                    MakePlan("Vegan Day E", goal,
                        MakeMeal("Breakfast","Tofu Scramble","Vegan egg substitute",380,24,24,14,
                            new[]{"Firm tofu scrambled","Turmeric","Nutritional yeast","Spinach","Tomato","Sourdough toast"}),
                        MakeMeal("Lunch","Black Bean Tacos","Mexican vegan lunch",500,20,66,12,
                            new[]{"Black beans","Corn tortillas","Mango salsa","Avocado","Cabbage slaw","Lime"}),
                        MakeMeal("Snack","Dates & Nut Butter","Natural sweet snack",260,6,38,10,
                            new[]{noNuts?"Dates & tahini":"Medjool dates & almond butter","Cinnamon"}),
                        MakeMeal("Dinner","Vegan Spaghetti Bolognese","Plant-based pasta classic",540,22,72,10,
                            new[]{$"Lentil & walnut bolognese",pastaStr,"Tomato sauce","Fresh basil","Vegan parmesan"}),
                        "Vegan tip: Lentils + walnuts make a surprisingly meaty bolognese sauce."),

                    MakePlan("Vegan Day F", goal,
                        MakeMeal("Breakfast","Mango Chia Pudding","Tropical vegan breakfast",360,10,54,10,
                            new[]{$"Chia in {milkStr}","Mango puree","Lime zest","Coconut flakes",noNuts?"Hemp seeds":"Pistachios"}),
                        MakeMeal("Lunch","Falafel Bowl","Middle Eastern vegan bowl",520,20,64,14,
                            new[]{"Baked falafel","Hummus",grainStr,"Tabbouleh","Cucumber","Pickled veg","Tahini"}),
                        MakeMeal("Snack","Rice Cakes & Avocado","Light vegan snack",200,4,26,8,
                            new[]{"Rice cakes","Mashed avocado","Lemon juice","Sesame seeds"}),
                        MakeMeal("Dinner","Jackfruit Curry","Pulled meat substitute",540,16,70,14,
                            new[]{"Young jackfruit","Coconut milk","Tomatoes","Spice paste","Coriander",grainStr}),
                        "Vegan tip: Young green jackfruit absorbs flavours like pulled pork — great in curries and tacos."),

                    MakePlan("Vegan Day G", goal,
                        MakeMeal("Breakfast","Peanut Butter Banana Toast","Quick vegan breakfast",400,14,58,12,
                            new[]{noNuts?"Sunflower butter banana toast":"Peanut butter on toast","Banana slices","Chia seeds","Honey"}),
                        MakeMeal("Lunch","Vietnamese Spring Rolls","Fresh vegan rolls",440,14,62,12,
                            new[]{"Rice paper rolls","Tofu","Avocado","Cucumber","Carrot","Mint","Peanut dipping sauce"}),
                        MakeMeal("Snack","Roasted Chickpeas","Crunchy protein snack",220,10,28,6,
                            new[]{"Spiced roasted chickpeas","Smoked paprika","Cumin"}),
                        MakeMeal("Dinner","Vegan Shepherd's Pie","Comforting vegan bake",560,20,72,12,
                            new[]{"Lentil & vegetable filling","Mashed potato topping","Rosemary","Vegan gravy"}),
                        "Vegan tip: Nutritional yeast, seaweed, and fermented foods help cover B12 and iodine.")
                });
            }
            else if (isVeg)
            {
                plans.AddRange(new[] {
                    MakePlan("Veg Day A", goal,
                        MakeMeal("Breakfast","Greek Yogurt Parfait","Probiotic-rich breakfast",380,18,48,8,
                            new[]{yogurtStr,"Granola","Mixed berries","Honey",noNuts?"Pumpkin seeds":"Walnuts"}),
                        MakeMeal("Lunch","Caprese Panini","Italian veg lunch",480,22,54,16,
                            new[]{breadStr,"Fresh mozzarella","Tomato","Basil","Balsamic glaze","Olive oil"}),
                        MakeMeal("Snack","Apple & Cheese","Classic veg snack",220,8,24,10,
                            new[]{noNuts?"Apple slices":"Apple slices & cheese",cheeseStr}),
                        MakeMeal("Dinner","Paneer Curry","Indian protein-rich dinner",560,28,52,22,
                            new[]{"Paneer","Spinach (palak)","Tomato gravy","Spices","Cream",grainStr}),
                        "Vegetarian tip: Dairy and eggs are excellent protein sources to complement plant foods."),

                    MakePlan("Veg Day B", goal,
                        MakeMeal("Breakfast","Veggie Omelette","Protein-packed morning",400,24,12,26,
                            new[]{"3-egg omelette","Spinach","Mushrooms","Bell pepper","Feta",breadStr}),
                        MakeMeal("Lunch","Lentil Soup & Bread","Filling veg lunch",480,22,64,8,
                            new[]{"Spiced lentil soup","Carrots","Celery","Cumin",breadStr}),
                        MakeMeal("Snack","Hummus & Veggie Sticks","Plant protein snack",220,10,24,8,
                            new[]{"Hummus","Carrot","Cucumber","Bell pepper"}),
                        MakeMeal("Dinner","Mushroom Pasta","Rich vegetarian pasta",540,20,68,14,
                            new[]{pastaStr,"Mixed mushrooms","Cream sauce","Parmesan","Garlic","Thyme"}),
                        "Vegetarian tip: Eggs are one of the most complete protein sources available."),

                    MakePlan("Veg Day C", goal,
                        MakeMeal("Breakfast","Smoothie & Overnight Oats","Double breakfast",420,16,60,10,
                            new[]{$"Oats with {milkStr}","Chia seeds","Banana + berry smoothie",noNuts?"Sunflower seeds":"Almonds"}),
                        MakeMeal("Lunch","Veggie Burrito Bowl","Tex-Mex veg bowl",500,20,66,12,
                            new[]{grainStr,"Black beans","Corn","Avocado","Salsa","Sour cream","Cheese"}),
                        MakeMeal("Snack","Cottage Cheese & Fruit","Protein-rich snack",200,16,18,4,
                            new[]{cheeseStr,"Pineapple chunks","Cinnamon"}),
                        MakeMeal("Dinner","Egg Fried Rice","Asian veg comfort food",520,18,68,14,
                            new[]{grainStr,"2 eggs","Mixed vegetables","Soy sauce","Sesame oil","Spring onion"}),
                        "Vegetarian tip: Include a variety of colours on your plate to cover all micronutrients."),

                    MakePlan("Veg Day D", goal,
                        MakeMeal("Breakfast","Avocado Toast with Egg","Trendy protein breakfast",400,18,36,20,
                            new[]{breadStr,"Avocado","Poached egg","Chili flakes","Lemon","Microgreens"}),
                        MakeMeal("Lunch","Mediterranean Salad","Refreshing veg salad",460,14,46,22,
                            new[]{"Feta cheese","Olives","Cucumber","Tomato","Red onion","Quinoa","Olive oil"}),
                        MakeMeal("Snack","Yogurt & Muesli","Gut-healthy snack",240,12,30,6,
                            new[]{yogurtStr,"Muesli",noNuts?"Dried fruit":"Dried fruit & nuts"}),
                        MakeMeal("Dinner","Vegetable Lasagne","Comforting Italian bake",580,24,66,18,
                            new[]{"Lasagne sheets","Ricotta","Spinach","Zucchini","Tomato sauce","Mozzarella"}),
                        "Vegetarian tip: Fermented dairy (yogurt, kefir) supports a healthy gut microbiome."),

                    MakePlan("Veg Day E", goal,
                        MakeMeal("Breakfast","Banana Pancakes","Weekend veg treat",380,14,56,10,
                            new[]{$"Pancakes with {milkStr}","Banana","Maple syrup","Berries","Cream"}),
                        MakeMeal("Lunch","Tofu & Veggie Wrap","Asian-inspired veg wrap",480,22,56,14,
                            new[]{wrapStr,"Marinated tofu","Avocado","Cucumber","Carrot","Sriracha mayo"}),
                        MakeMeal("Snack","Rice Crackers & Dip","Light afternoon snack",200,6,28,6,
                            new[]{"Rice crackers","Guacamole or hummus"}),
                        MakeMeal("Dinner","Paneer Tikka Masala","Restaurant-style veg curry",560,30,52,22,
                            new[]{"Paneer tikka","Masala gravy","Cream","Spices",grainStr,"Naan"}),
                        "Vegetarian tip: Paneer, tofu, and tempeh are high-protein meat alternatives."),

                    MakePlan("Veg Day F", goal,
                        MakeMeal("Breakfast","Acai Bowl","Superfood veg bowl",360,12,54,10,
                            new[]{"Acai base","Granola",noNuts?"Seeds":"Nuts","Banana","Coconut flakes","Honey"}),
                        MakeMeal("Lunch","Margherita Pizza (thin crust)","Classic Italian veg",520,20,62,16,
                            new[]{"Thin pizza base","Tomato sauce","Mozzarella","Fresh basil","Olive oil"}),
                        MakeMeal("Snack","Boiled Eggs & Fruit","Protein + natural sugar",220,14,16,8,
                            new[]{"2 hard-boiled eggs","Apple or banana"}),
                        MakeMeal("Dinner","Thai Green Curry","Fragrant veg Thai",540,18,64,16,
                            new[]{"Thai green curry paste","Tofu","Coconut milk","Green beans","Eggplant",grainStr}),
                        "Vegetarian tip: Zinc is found in dairy, eggs, nuts, and legumes — vary your sources daily."),

                    MakePlan("Veg Day G", goal,
                        MakeMeal("Breakfast","Bircher Muesli","Swiss overnight breakfast",400,16,56,10,
                            new[]{$"Muesli soaked in {milkStr}",yogurtStr,"Apple","Berries",noNuts?"Seeds":"Walnuts"}),
                        MakeMeal("Lunch","Halloumi Salad","Grilled cheese veg salad",500,24,36,26,
                            new[]{"Grilled halloumi","Mixed greens","Watermelon","Cucumber","Mint","Lemon dressing"}),
                        MakeMeal("Snack","Fruit Smoothie","Refreshing veg snack",200,6,34,4,
                            new[]{$"Mango+spinach+{milkStr} smoothie","Chia seeds"}),
                        MakeMeal("Dinner","Shakshuka","Middle Eastern egg dish",520,24,42,22,
                            new[]{"Eggs poached in tomato sauce","Bell peppers","Onion","Feta","Cumin","Paprika",breadStr}),
                        "Vegetarian tip: Shakshuka is a perfect protein-rich dinner that takes just 20 minutes.")
                });
            }
            else
            {
                // Standard / omnivore diet
                plans.AddRange(new[] {
                    MakePlan("Day A", goal,
                        MakeMeal("Breakfast","Oatmeal & Banana","Slow-release energy",380,14,58,8,
                            new[]{$"Oats with {milkStr}","Banana",noNuts?"Sunflower seeds":"Almonds","Honey","Cinnamon"}),
                        MakeMeal("Lunch","Chicken & Rice Bowl","Classic balanced lunch",540,42,52,12,
                            new[]{$"Grilled chicken",grainStr,"Broccoli","Carrots","Soy sauce","Sesame oil"}),
                        MakeMeal("Snack","Greek Yogurt","Probiotic protein snack",180,14,16,4,
                            new[]{yogurtStr,"Berries","Honey"}),
                        MakeMeal("Dinner","Salmon & Sweet Potato","Omega-3 evening meal",600,44,42,18,
                            new[]{"Baked salmon","Roasted sweet potato","Asparagus","Lemon butter"}),
                        "Tip: Fill half your plate with vegetables at every meal for optimal nutrients."),

                    MakePlan("Day B", goal,
                        MakeMeal("Breakfast","Egg & Veggie Scramble","Protein-rich start",360,22,16,22,
                            new[]{"3 scrambled eggs","Spinach","Tomato","Mushrooms","Whole grain toast"}),
                        MakeMeal("Lunch","Turkey Sandwich","Lean deli-style lunch",480,34,48,12,
                            new[]{breadStr,"Turkey breast","Avocado","Lettuce","Tomato","Mustard"}),
                        MakeMeal("Snack","Apple & Cheese","Balanced snack",220,8,22,10,
                            new[]{"Apple","Cheddar slices"}),
                        MakeMeal("Dinner","Beef Stir-Fry","Iron-rich evening meal",580,40,50,16,
                            new[]{$"Lean beef strips",grainStr,"Mixed vegetables","Oyster sauce","Ginger"}),
                        "Tip: Aim for 3–5 servings of vegetables and 2–3 servings of fruit every day."),

                    MakePlan("Day C", goal,
                        MakeMeal("Breakfast","Smoothie Bowl","Nutrient-dense morning",400,16,58,10,
                            new[]{"Blended berries + banana","Granola",noNuts?"Seeds":"Almonds","Coconut flakes","Honey"}),
                        MakeMeal("Lunch","Tuna Pasta Salad","Mediterranean style",500,34,54,10,
                            new[]{pastaStr,"Canned tuna","Cherry tomatoes","Olives","Cucumber","Lemon dressing"}),
                        MakeMeal("Snack","Rice Cakes & Hummus","Light afternoon snack",200,8,28,4,
                            new[]{"Rice cakes","Hummus","Cucumber"}),
                        MakeMeal("Dinner","Chicken Curry","Spiced protein dinner",560,42,48,14,
                            new[]{"Chicken breast","Curry sauce","Spinach","Tomatoes",grainStr,"Naan"}),
                        "Tip: Eating a variety of protein sources ensures you get all essential amino acids."),

                    MakePlan("Day D", goal,
                        MakeMeal("Breakfast","Avocado Toast & Eggs","Trendy balanced breakfast",420,20,36,22,
                            new[]{breadStr,"Avocado","2 poached eggs","Chili flakes","Lemon","Cherry tomatoes"}),
                        MakeMeal("Lunch","Minestrone Soup","Vitamin-packed lunch",440,18,58,8,
                            new[]{"Mixed beans","Vegetables","Pasta","Tomato broth","Parmesan",breadStr}),
                        MakeMeal("Snack","Trail Mix","Energy-boosting snack",280,8,28,16,
                            new[]{noNuts?"Seed & dried fruit mix":"Mixed nuts & dried fruits","Dark chocolate"}),
                        MakeMeal("Dinner","Grilled Pork Chop & Veg","Lean protein dinner",560,44,32,20,
                            new[]{"Grilled pork chop","Roasted vegetables","Mashed sweet potato","Apple sauce"}),
                        "Tip: Don't skip meals — consistent eating keeps energy levels and metabolism stable."),

                    MakePlan("Day E", goal,
                        MakeMeal("Breakfast","Pancakes & Berries","Weekend-style breakfast",400,14,62,10,
                            new[]{$"Pancakes with {milkStr}","Fresh berries","Maple syrup",yogurtStr}),
                        MakeMeal("Lunch","Prawn & Quinoa Salad","Seafood protein salad",480,36,42,12,
                            new[]{"Grilled prawns","Quinoa","Avocado","Mango","Mixed greens","Lime vinaigrette"}),
                        MakeMeal("Snack","Boiled Eggs","Simple protein fix",160,12,2,10,
                            new[]{"2 hard-boiled eggs","Salt & pepper"}),
                        MakeMeal("Dinner","Beef Tacos","Fun family dinner",580,38,52,16,
                            new[]{"Lean beef mince","Taco shells","Guacamole","Salsa","Lettuce","Cheese","Sour cream"}),
                        "Tip: Seafood twice a week provides omega-3 fatty acids for heart and brain health."),

                    MakePlan("Day F", goal,
                        MakeMeal("Breakfast","Porridge & Fruit","Classic comforting start",360,12,58,8,
                            new[]{$"Porridge with {milkStr}","Stewed apple","Cinnamon","Raisins",noNuts?"Pumpkin seeds":"Walnuts"}),
                        MakeMeal("Lunch","BLT Salad Bowl","Deconstructed classic",460,22,32,22,
                            new[]{"Bacon","Lettuce","Tomato","Boiled egg","Avocado","Ranch dressing",breadStr}),
                        MakeMeal("Snack","Celery & Peanut Butter","Crunchy snack",220,8,14,14,
                            new[]{noNuts?"Celery & tahini":"Celery & peanut butter","Raisins"}),
                        MakeMeal("Dinner","Roast Chicken & Veg","Sunday roast style",600,48,36,18,
                            new[]{"Roast chicken leg","Roasted potatoes","Carrots","Green beans","Gravy"}),
                        "Tip: Cooking at home gives you full control over ingredients and portion sizes."),

                    MakePlan("Day G", goal,
                        MakeMeal("Breakfast","Bircher Muesli","Swiss-style overnight oats",380,14,54,10,
                            new[]{$"Muesli in {milkStr}","Apple","Berries",yogurtStr,noNuts?"Seeds":"Almonds"}),
                        MakeMeal("Lunch","Fish Tacos","Coastal-style lunch",500,32,52,14,
                            new[]{"Battered white fish","Corn tortillas","Cabbage slaw","Avocado","Lime crema","Salsa"}),
                        MakeMeal("Snack","Fruit & Yogurt","Fresh afternoon snack",200,10,28,4,
                            new[]{yogurtStr,"Seasonal fruit","Honey"}),
                        MakeMeal("Dinner","Lamb Kofta & Salad","Middle Eastern dinner",580,40,40,22,
                            new[]{"Lamb kofta skewers","Tabbouleh","Hummus","Pita bread","Tzatziki"}),
                        "Tip: Plan your meals on Sunday to stay on track and reduce food waste.")
                });
            }

            // Goal-specific tip injection
            string goalTip = goal switch
            {
                "LoseWeight"  => "🔥 Weight loss: Aim for a 300–500 calorie deficit. Prioritise protein to preserve muscle.",
                "GainMuscle"  => "💪 Muscle gain: Eat 0.7–1g protein per lb bodyweight. Surplus of ~300 calories supports growth.",
                _             => "⚖️ Maintenance: Your diet looks balanced. Stay consistent and listen to your body."
            };

            foreach (var p in plans)
                p.TipOfTheDay = p.TipOfTheDay + " | " + goalTip;

            return plans;
        }

        private static DietPlan MakePlan(string tag, string goal, Meal b, Meal l, Meal s, Meal d, string tip)
        {
            var plan = new DietPlan
            {
                Meals = new List<Meal> { b, l, s, d },
                TipOfTheDay = tip,
                TotalCalories = b.Calories + l.Calories + s.Calories + d.Calories,
                TotalProtein  = b.Protein  + l.Protein  + s.Protein  + d.Protein,
                TotalCarbs    = b.Carbs    + l.Carbs    + s.Carbs    + d.Carbs,
                TotalFat      = b.Fat      + l.Fat      + s.Fat      + d.Fat
            };
            return plan;
        }

        private static Meal MakeMeal(string name, string title, string desc, int cal, int pro, int carb, int fat, string[] items)
            => new Meal { Name = name, Title = title, Description = desc, Calories = cal, Protein = pro, Carbs = carb, Fat = fat, Items = items.ToList() };
    }
}
