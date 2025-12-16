using AutoMapper;
using BLL.DTOs;
using BLL.Helper;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class MealRecommendationService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();

        public static List<MealRecommendationDTO> GetRecommendationsForUser(int userId)
        {
            var user = DataAccessFactory.User().Get(userId);

            double bmr = 2000; // default 
            if (user.HeightCM.HasValue && user.WeightKG.HasValue && user.DateOfBirth.HasValue)
            {
                int age = DateTime.Now.Year - user.DateOfBirth.Value.Year;
                double weight = user.WeightKG.Value;
                double height = user.HeightCM.Value;
                bmr = 10 * weight + 6.25 * height - 5 * age + 5;
                double multiplier = 1.2 + ((int)user.ActivityLevel * 0.175);
                bmr *= multiplier;
            }

            double targetCalories = bmr;
            if (user.Goal == GoalType.LoseWeight) targetCalories *= 0.85;
            else if (user.Goal == GoalType.GainMuscle) targetCalories *= 1.15;

            int minCal = (int)(targetCalories * 0.15);
            int maxCal = (int)(targetCalories * 0.75);

            var meals = DataAccessFactory.MealRec().GetMealsByCalorieRange(minCal, maxCal);
            return mapper.Map<List<MealRecommendationDTO>>(meals);
        }
    }
}
