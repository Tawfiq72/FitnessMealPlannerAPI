namespace DAL.Migrations
{
    using DAL.Models;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DAL.Models.MealPlannerDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DAL.Models.MealPlannerDbContext context)
        {
            if (context.Users.Any())
                return; // Already seeded, skip

            var random = new Random();

            // -------------------- USERS --------------------
            var users = new List<User>();
            string[] names = { "John Doe", "Jane Smith", "Michael Lee", "Sarah Connor", "Tom Brown", "Alice White" };
            string[] emails = { "john@fit.com", "jane@fit.com", "mike@fit.com", "sarah@fit.com", "tom@fit.com", "alice@fit.com" };

            for (int i = 0; i < names.Length; i++)
            {
                users.Add(new User
                {
                    Email = emails[i],
                    Name = names[i],
                    PasswordHash = "hashed123",
                    DateOfBirth = DateTime.Now.AddYears(-random.Next(20, 40)),
                    HeightCM = random.Next(160, 185),
                    WeightKG = random.Next(55, 90),
                    ActivityLevel = (ActivityLevel)random.Next(0, 5),
                    Goal = (GoalType)random.Next(0, 3),
                    CreatedAt = DateTime.Now
                });
            }

            context.Users.AddRange(users);
            context.SaveChanges();

            // -------------------- INGREDIENTS --------------------
            var ingredients = new List<Ingredient>
    {
        new Ingredient { Name = "Chicken Breast", CaloriesPer100g = 165, ProteinPer100g = 31, CarbsPer100g = 0, FatPer100g = 3.6 },
        new Ingredient { Name = "Brown Rice", CaloriesPer100g = 111, ProteinPer100g = 2.6, CarbsPer100g = 23, FatPer100g = 0.9 },
        new Ingredient { Name = "Broccoli", CaloriesPer100g = 55, ProteinPer100g = 4.0, CarbsPer100g = 11, FatPer100g = 0.5 },
        new Ingredient { Name = "Salmon", CaloriesPer100g = 208, ProteinPer100g = 20, CarbsPer100g = 0, FatPer100g = 13 },
        new Ingredient { Name = "Egg", CaloriesPer100g = 155, ProteinPer100g = 13, CarbsPer100g = 1.1, FatPer100g = 11 },
        new Ingredient { Name = "Oats", CaloriesPer100g = 389, ProteinPer100g = 16.9, CarbsPer100g = 66.3, FatPer100g = 6.9 },
        new Ingredient { Name = "Milk", CaloriesPer100g = 42, ProteinPer100g = 3.4, CarbsPer100g = 5, FatPer100g = 1 },
        new Ingredient { Name = "Banana", CaloriesPer100g = 89, ProteinPer100g = 1.1, CarbsPer100g = 23, FatPer100g = 0.3 },
        new Ingredient { Name = "Sweet Potato", CaloriesPer100g = 86, ProteinPer100g = 1.6, CarbsPer100g = 20, FatPer100g = 0.1 },
        new Ingredient { Name = "Almonds", CaloriesPer100g = 579, ProteinPer100g = 21, CarbsPer100g = 22, FatPer100g = 50 }
    };

            context.Ingredients.AddRange(ingredients);
            context.SaveChanges();

            // -------------------- MEALS --------------------
      
            var meals = new List<Meal>();

            var mealList = new List<(string Name, MealCategory Type)>
            {
                ("Oatmeal Breakfast", MealCategory.Breakfast),
                ("Boiled Eggs", MealCategory.Breakfast),
                ("Banana Smoothie", MealCategory.Snack),
                ("Grilled Chicken Bowl", MealCategory.Lunch),
                ("Sweet Potato Lunch", MealCategory.Lunch),
                ("Salmon Salad", MealCategory.Dinner),
                ("Veggie Stir Fry", MealCategory.Dinner)
            };

            foreach (var m in mealList)
            {
                meals.Add(new Meal
                {
                    Name = m.Name,
                    Description = "A healthy and delicious option for your diet.",
                    Calories = random.Next(200, 600),
                    ProteinGrams = random.Next(10, 40),
                    CarbsGrams = random.Next(10, 70),
                    FatGrams = random.Next(5, 25),
                    ServingSize = random.Next(100, 250),
                    ServingUnit = "g",
                    ImageUrl = $"https://example.com/{m.Name.Replace(" ", "").ToLower()}.jpg",
                    IsPublic = true,
                    MealType = m.Type // ✅ assign category here
                });
            }

            context.Meals.AddRange(meals);
            context.SaveChanges();




            // -------------------- MEAL INGREDIENTS --------------------
            var mealIngredients = new List<MealIngredient>();
            foreach (var meal in meals)
            {
                var usedIngredients = ingredients.OrderBy(x => random.Next()).Take(2).ToList();
                foreach (var ing in usedIngredients)
                {
                    mealIngredients.Add(new MealIngredient
                    {
                        Meal = meal,
                        Ingredient = ing,
                        Quantity = random.Next(50, 150),
                        Unit = "g"
                    });
                }
            }

            context.MealIngredients.AddRange(mealIngredients);
            context.SaveChanges();

            // -------------------- MEAL PLANS & ITEMS --------------------
            var mealPlans = new List<MealPlan>();
            foreach (var user in users)
            {
                var plan = new MealPlan
                {
                    User = user,
                    Title = $"{user.Name.Split(' ')[0]}'s Weekly Plan",
                    Date = DateTime.Now
                };
                mealPlans.Add(plan);
            }

            context.MealPlans.AddRange(mealPlans);
            context.SaveChanges();

            var planItems = new List<MealPlanItem>();
            foreach (var plan in mealPlans)
            {
                var dailyMeals = meals.OrderBy(x => random.Next()).Take(3).ToList();
                var times = Enum.GetValues(typeof(MealCategory)).Cast<MealCategory>().ToArray();

                for (int i = 0; i < dailyMeals.Count; i++)
                {
                    planItems.Add(new MealPlanItem
                    {
                        MealPlan = plan,
                        Meal = dailyMeals[i],
                        MealTime = times[i % times.Length],
                        Servings = random.NextDouble() * 2 + 0.5
                    });
                }
            }

            context.MealPlanItems.AddRange(planItems);
            context.SaveChanges();

            // -------------------- USER PREFERENCES --------------------
            string[] dietTypes = { "Keto", "Vegan", "High Protein", "Low Carb" };
            foreach (var user in users)
            {
                context.UserPreferences.Add(new UserPreference
                {
                    User = user,
                    DietType = dietTypes[random.Next(dietTypes.Length)],
                    Allergies = random.Next(0, 2) == 0 ? "None" : "Peanuts"
                });
            }
            context.SaveChanges();

            // -------------------- REMINDERS --------------------
            foreach (var user in users)
            {
                context.Reminders.Add(new Reminder
                {
                    User = user,
                    Title = "Stay Hydrated",
                    Message = "Drink at least 8 glasses of water today!",
                    RemindAt = DateTime.Now.AddHours(random.Next(1, 5)),
                    IsSent = false
                });
            }

            context.SaveChanges();

        }
    }
}