using AutoMapper;
using BLL.DTOs;
using BLL.Helper;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class MealPlanGeneratorService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();

        public static GeneratedMealPlanDTO GenerateAndSaveDailyPlan(int userId)
        {
            var user = DataAccessFactory.MealPlanGen().GetUserWithPreferences(userId);
            if (user == null)
                throw new Exception("User not found.");

            string dietPref = user.Preferences?.DietType?.Trim()?.ToLowerInvariant() ?? string.Empty;
            string allergy = user.Preferences?.Allergies?.Trim()?.ToLowerInvariant() ?? string.Empty;

            double targetCalories = CalculateDailyCalorieTarget(user);
            double breakfastTarget = targetCalories * 0.30;
            double lunchTarget = targetCalories * 0.40;
            double dinnerTarget = targetCalories * 0.25;
            double snackTarget = targetCalories * 0.05;

            var allMeals = DataAccessFactory.MealPlanGen().GetAvailableMeals() ?? new List<Meal>();
            if (!allMeals.Any())
                throw new Exception("No meals found in database.");

            allMeals = FilterMealsByDiet(allMeals, dietPref);
            allMeals = FilterMealsByAllergy(allMeals, allergy);

            var breakfastPool = allMeals.Where(m => m.MealType == MealCategory.Breakfast).ToList();
            var lunchPool = allMeals.Where(m => m.MealType == MealCategory.Lunch).ToList();
            var dinnerPool = allMeals.Where(m => m.MealType == MealCategory.Dinner).ToList();
            var snackPool = allMeals.Where(m => m.MealType == MealCategory.Snack).ToList();

            var rand = new Random();

            var breakfast = SelectMealsForTarget(breakfastPool, breakfastTarget, rand);
            var lunch = SelectMealsForTarget(lunchPool, lunchTarget, rand);
            var dinner = SelectMealsForTarget(dinnerPool, dinnerTarget, rand);
            var snacks = SelectMealsForTarget(snackPool, snackTarget, rand);

            var selectedMeals = new List<Tuple<Meal, double>>();
            selectedMeals.AddRange(breakfast);
            selectedMeals.AddRange(lunch);
            selectedMeals.AddRange(dinner);
            selectedMeals.AddRange(snacks);

            var plan = new MealPlan
            {
                UserId = user.Id,
                Title = $"{user.Name?.Split(' ')[0] ?? "User"}'s Auto Plan - {DateTime.Today:yyyy-MM-dd}",
                Date = DateTime.Today
            };

            var items = selectedMeals.Select(m => new MealPlanItem
            {
                MealId = m.Item1.Id,
                Servings = m.Item2,
                MealTime = MapMealCategoryToMealTime(m.Item1.MealType)
            }).ToList();

            DataAccessFactory.MealPlanGen().SaveGeneratedMealPlan(plan, items);

            double totalCalories = selectedMeals.Sum(m => m.Item1.Calories * m.Item2);

            var mealDTOs = selectedMeals.Select(m => new MealDTO
            {
                Id = m.Item1.Id,
                Name = m.Item1.Name,
                Description = m.Item1.Description,
                Calories = m.Item1.Calories,
                ProteinGrams = m.Item1.ProteinGrams,
                CarbsGrams = m.Item1.CarbsGrams,
                FatGrams = m.Item1.FatGrams,
                ServingSize = m.Item1.ServingSize,
                ServingUnit = m.Item1.ServingUnit,
                ImageUrl = m.Item1.ImageUrl,
                IsPublic = m.Item1.IsPublic,
                MealType = m.Item1.MealType
            }).ToList();

            var mealItems = selectedMeals.Select(m => new MealPlanItemDTO
            {
                MealId = m.Item1.Id,
                MealName = m.Item1.Name,
                MealTime = m.Item1.MealType.ToString(),
                Servings = m.Item2
            }).ToList();

            return new GeneratedMealPlanDTO
            {
                UserId = user.Id,
                Date = DateTime.Today,
                TargetCalories = targetCalories,
                TotalCalories = Math.Round(totalCalories, 2),
                Meals = mealDTOs
            };
        }

        private static List<Tuple<Meal, double>> SelectMealsForTarget(List<Meal> pool, double target, Random rand)
        {
            var selected = new List<Tuple<Meal, double>>();
            if (pool == null || !pool.Any()) return selected;

            var shuffled = pool.OrderBy(x => rand.Next()).Take(4).ToList();
            double total = 0;

            foreach (var meal in shuffled)
            {
                if (total >= target) break;
                selected.Add(Tuple.Create(meal, 1.0));
                total += meal.Calories;
            }

            if (total < target && selected.Any())
            {
                var largest = selected.OrderByDescending(x => x.Item1.Calories).First();
                double needed = target - total;
                double extraServ = Math.Round(needed / largest.Item1.Calories, 2);
                double newServ = Math.Min(largest.Item2 + extraServ, 3.0);
                int idx = selected.IndexOf(largest);
                selected[idx] = Tuple.Create(largest.Item1, newServ);
            }

            return selected;
        }

        private static double CalculateDailyCalorieTarget(User user)
        {
            if (user == null) return 2000;
            if (!user.WeightKG.HasValue || !user.HeightCM.HasValue || !user.DateOfBirth.HasValue) return 2000;

            int age = DateTime.Today.Year - user.DateOfBirth.Value.Year;
            if (user.DateOfBirth.Value.Date > DateTime.Today.AddYears(-age)) age--;

            double bmr = 10 * user.WeightKG.Value + 6.25 * user.HeightCM.Value - 5 * age + 5;

            double multiplier = 1.2;
            switch (user.ActivityLevel)
            {
                case ActivityLevel.Sedentary:
                    multiplier = 1.2; break;
                case ActivityLevel.Light:
                    multiplier = 1.375; break;
                case ActivityLevel.Moderate:
                    multiplier = 1.55; break;
                case ActivityLevel.Active:
                    multiplier = 1.725; break;
                case ActivityLevel.VeryActive:
                    multiplier = 1.9; break;
            }

            double daily = bmr * multiplier;

            switch (user.Goal)
            {
                case GoalType.LoseWeight:
                    daily -= 500; break;
                case GoalType.GainMuscle:
                    daily += 500; break;
            }

            return Math.Max(1000, daily);
        }

        private static MealCategory MapMealCategoryToMealTime(MealCategory cat)
        {
            switch (cat)
            {
                case MealCategory.Breakfast:
                    return MealCategory.Breakfast;
                case MealCategory.Lunch:
                    return MealCategory.Lunch;
                case MealCategory.Dinner:
                    return MealCategory.Dinner;
                default:
                    return MealCategory.Snack;
            }
        }

        private static List<Meal> FilterMealsByDiet(List<Meal> meals, string dietPref)
        {
            if (string.IsNullOrEmpty(dietPref)) return meals;

            dietPref = dietPref.ToLowerInvariant();

            if (dietPref.Contains("vegan"))
            {
                return meals.Where(m =>
                    !(m.Name != null && (m.Name.ToLower().Contains("chicken")
                        || m.Name.ToLower().Contains("egg")
                        || m.Name.ToLower().Contains("salmon")))).ToList();
            }

            if (dietPref.Contains("high protein"))
                return meals.Where(m => m.ProteinGrams >= 20).ToList();

            if (dietPref.Contains("low carb"))
                return meals.Where(m => m.CarbsGrams <= 35).ToList();

            return meals;
        }

        private static List<Meal> FilterMealsByAllergy(List<Meal> meals, string allergy)
        {
            if (string.IsNullOrEmpty(allergy)) return meals;
            allergy = allergy.ToLowerInvariant();

            if (allergy.Contains("peanut"))
                meals = meals.Where(m => !(m.Name.ToLower().Contains("peanut") || m.Description.ToLower().Contains("peanut"))).ToList();
            if (allergy.Contains("milk"))
                meals = meals.Where(m => !(m.Name.ToLower().Contains("milk") || m.Description.ToLower().Contains("milk"))).ToList();
            if (allergy.Contains("egg"))
                meals = meals.Where(m => !(m.Name.ToLower().Contains("egg") || m.Description.ToLower().Contains("egg"))).ToList();
            if (allergy.Contains("fish"))
                meals = meals.Where(m => !(m.Name.ToLower().Contains("fish") || m.Description.ToLower().Contains("fish") || m.Description.ToLower().Contains("salmon"))).ToList();

            return meals;
        }
    }
}
