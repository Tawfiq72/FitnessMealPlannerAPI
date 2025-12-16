using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IMealPlanGeneratorRepo
    {
        List<Meal> GetAvailableMeals();
        User GetUserWithPreferences(int userId);
        void SaveGeneratedMealPlan(MealPlan mealPlan, List<MealPlanItem> items);
        IEnumerable<MealPlan> GetUserMealPlans(int userId);
        void DeleteMealPlanByDate(int userId, DateTime date);
        void DeleteAllMealPlans(int userId);
    }
}
