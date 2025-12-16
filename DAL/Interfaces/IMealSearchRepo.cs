using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IMealSearchRepo
    {
        // Search meals by partial name match



        List<Meal> SearchByName(string keyword);
       

        // Filter by calorie range
        List<Meal> FilterByCalories(int minCalories, int maxCalories);

        // Filter meals by ingredient name (optional)
        List<Meal> FilterByIngredient(string ingredientName);

        // Combine multiple criteria (optional advanced)
        List<Meal> SearchAdvanced(string nameKeyword, int? minCal, int? maxCal, bool? isPublic);
    }
}
