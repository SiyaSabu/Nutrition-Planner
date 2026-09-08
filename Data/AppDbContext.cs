using Microsoft.EntityFrameworkCore;
using NutritionPlannerWeb.Models;

namespace NutritionPlannerWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.DietaryPreference).HasDefaultValue("None");
                e.Property(u => u.HealthGoal).HasDefaultValue("Maintain");
                e.Property(u => u.Allergies).HasDefaultValue("None");
                e.Property(u => u.DailyCalorieTarget).HasDefaultValue(2000);
            });
        }
    }
}
