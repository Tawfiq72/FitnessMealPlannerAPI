using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class MealRecommendationRepo: IMealRecommendationRepo
    {
        MealPlannerDbContext db;

        internal MealRecommendationRepo()
        {
            db = new MealPlannerDbContext();
        }

        public List<Meal> GetMealsByCalorieRange(int minCalories, int maxCalories)
        {
            var meals = from m in db.Meals
                        where m.Calories >= minCalories && m.Calories <= maxCalories
                        select m;

            return meals.ToList();

        }

        public List<Meal> GetMealsByMealTime(MealCategory mealTime)
        {
            var result = (from i in db.MealPlanItems
                          join m in db.Meals on i.MealId equals m.Id
                          where i.MealTime == mealTime
                          select m).Distinct().ToList();
            return result;
        }
    }
}
