using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IMealRecommendationRepo
    {
        List<Meal> GetMealsByCalorieRange(int minCalories, int maxCalories);
        List<Meal> GetMealsByMealTime(MealCategory mealTime);

    }
}
