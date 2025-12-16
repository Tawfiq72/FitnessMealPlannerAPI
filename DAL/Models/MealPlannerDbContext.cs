using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MealPlannerDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<MealPlan> MealPlans { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<MealIngredient> MealIngredients { get; set; }
        public DbSet<MealPlanItem> MealPlanItems { get; set; }
        public DbSet<Reminder> Reminders { get; set; }
        public DbSet<UserMealLog> UserMealLogs { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }

        public DbSet<Token> Tokens { get; set; }

        public MealPlannerDbContext() : base("MealPlannerDbContext") { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Prevent cascade delete from User → UserMealLog
            modelBuilder.Entity<UserMealLog>()
                .HasRequired(l => l.User)
                .WithMany(u => u.UserMealLogs)
                .HasForeignKey(l => l.UserId)
                .WillCascadeOnDelete(false);

            // Prevent cascade delete from Meal → UserMealLog
            modelBuilder.Entity<UserMealLog>()
                .HasRequired(l => l.Meal)
                .WithMany() // Meal doesn’t need a MealLogs collection, so leave blank
                .HasForeignKey(l => l.MealId)
                .WillCascadeOnDelete(false);
        }
    }


}
