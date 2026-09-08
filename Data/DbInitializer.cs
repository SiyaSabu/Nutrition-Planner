using Microsoft.EntityFrameworkCore;

namespace NutritionPlannerWeb.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            try
            {
                // Try to connect - if DB exists check for missing columns
                if (context.Database.CanConnect())
                {
                    PatchSchema(context);
                }
                else
                {
                    // DB doesn't exist - create fresh
                    context.Database.EnsureCreated();
                }
            }
            catch
            {
                // If anything fails - try fresh create
                try
                {
                    context.Database.EnsureDeleted();
                    context.Database.EnsureCreated();
                }
                catch { }
            }
        }

        private static void PatchSchema(AppDbContext context)
        {
            try
            {
                var conn = context.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open)
                    conn.Open();

                var existingCols = new List<string>();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA table_info(Users);";
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                        existingCols.Add(reader["name"].ToString()!.ToLower());
                }

                // If Users table doesn't exist at all
                if (existingCols.Count == 0)
                {
                    conn.Close();
                    context.Database.EnsureCreated();
                    return;
                }

                var toAdd = new Dictionary<string, string>
                {
                    { "dietarypreference",  "ALTER TABLE Users ADD COLUMN DietaryPreference TEXT DEFAULT 'None';" },
                    { "healthgoal",         "ALTER TABLE Users ADD COLUMN HealthGoal TEXT DEFAULT 'Maintain';" },
                    { "allergies",          "ALTER TABLE Users ADD COLUMN Allergies TEXT DEFAULT 'None';" },
                    { "dailycalorietarget", "ALTER TABLE Users ADD COLUMN DailyCalorieTarget INTEGER DEFAULT 2000;" }
                };

                foreach (var (col, sql) in toAdd)
                {
                    if (!existingCols.Contains(col))
                    {
                        using var cmd = conn.CreateCommand();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }

                conn.Close();
            }
            catch
            {
                // Patch failed - recreate
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }
        }
    }
}
