using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class MealPlanGeneratorRepo : IMealPlanGeneratorRepo
    {
        MealPlannerDbContext db;
        internal MealPlanGeneratorRepo()
        {
            db =new MealPlannerDbContext();
        }

        public List<Meal> GetAvailableMeals()
        {
            var meals = (from m in db.Meals.Include("MealIngredients.Ingredient")
                         where m.IsPublic
                         select m).ToList();

            return meals;
        }

        public User GetUserWithPreferences(int userId)
        {
            var user = (from u in db.Users.Include("Preferences")
                        where u.Id == userId
                        select u).FirstOrDefault();

            return user;
        }

        public void SaveGeneratedMealPlan(MealPlan mealPlan, List<MealPlanItem> items)
        {
            db.MealPlans.Add(mealPlan);
            db.SaveChanges();

            foreach (var item in items)
            {
                item.MealPlanId = mealPlan.Id;
                db.MealPlanItems.Add(item);
            }
            db.SaveChanges();
        }

        public IEnumerable<MealPlan> GetUserMealPlans(int userId)
        {
            var plans = (from p in db.MealPlans.Include("MealPlanItems.Meal")
                         where p.UserId == userId
                         select p).ToList();

            return plans;
        }

        public void DeleteMealPlanByDate(int userId, DateTime date)
        {
            var plans = (from p in db.MealPlans
                         where p.UserId == userId && p.Date == date
                         select p).ToList();

            if (plans.Any())
            {
                db.MealPlans.RemoveRange(plans);
                db.SaveChanges();
            }
        }

        public void DeleteAllMealPlans(int userId)
        {
            var plans = (from p in db.MealPlans
                         where p.UserId == userId
                         select p).ToList();

            if (plans.Any())
            {
                db.MealPlans.RemoveRange(plans);
                db.SaveChanges();
            }
        }

    }
}
