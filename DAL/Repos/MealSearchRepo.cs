using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class MealSearchRepo : IMealSearchRepo
    {
        MealPlannerDbContext db;

        internal MealSearchRepo()
        {
            db = new MealPlannerDbContext();
        }

        public List<Meal> SearchByName(string keyword)
        {
            var meals = from m in db.Meals
                        where m.Name.Contains(keyword)
                        select m;

            return meals.ToList();
        }

        public List<Meal> FilterByCalories(int minCalories, int maxCalories)
        {
            var meals = from m in db.Meals
                        where m.Calories >= minCalories && m.Calories <= maxCalories
                        select m;

            return meals.ToList();
        }

        public List<Meal> FilterByIngredient(string ingredientName)
        {
            var meals = (from m in db.Meals
                         join mi in db.MealIngredients on m.Id equals mi.MealId
                         join i in db.Ingredients on mi.IngredientId equals i.Id
                         where i.Name.Contains(ingredientName)
                         select m)
                         .Distinct();

            return meals.ToList();
        }

        public List<Meal> SearchAdvanced(string nameKeyword, int? minCal, int? maxCal, bool? isPublic)
        {
            var meals = from m in db.Meals
                        where (string.IsNullOrEmpty(nameKeyword) || m.Name.Contains(nameKeyword))
                           && (!minCal.HasValue || !maxCal.HasValue || (m.Calories >= minCal && m.Calories <= maxCal))
                           && (!isPublic.HasValue || m.IsPublic == isPublic)
                        select m;

            return meals.ToList();
        }
    }
}
