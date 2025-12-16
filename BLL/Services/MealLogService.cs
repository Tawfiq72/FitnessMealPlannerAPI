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
    public class MealLogService
    {
        private static readonly Mapper mapper = MapperHelper.GetMapper();
        
        public static UserMealLogDTO CreateLog(UserMealLogDTO dto)
        {
            if (dto == null) return null;

            var user = DataAccessFactory.User().Get(dto.UserId);
            if (user == null) return null;

            var meal = DataAccessFactory.Meal().Get(dto.MealId);
            if (meal == null) return null;

            var log = new UserMealLog
            {
                UserId = dto.UserId,
                MealId = dto.MealId,
                Servings = dto.Servings,
                ConsumedAt = dto.ConsumedAt == default(DateTime) ? DateTime.Now : dto.ConsumedAt
            };

            var created = DataAccessFactory.UserMealLog().Create(log);
            if (created == null) return null;

            return mapper.Map<UserMealLogDTO>(created);
        }

        public static List<UserMealLogDTO> GetLogsByUser(int userId)
        {
            var logs = DataAccessFactory.UserMealLog().GetByUser(userId);
            return mapper.Map<List<UserMealLogDTO>>(logs);
        }

        public static List<UserMealLogDTO> GetLogsByDate(int userId, DateTime date)
        {
            var logs = DataAccessFactory.UserMealLog().GetByDate(userId, date);
            return mapper.Map<List<UserMealLogDTO>>(logs);
        }

        // Daily summary aggregates
        public static DailySummaryDTO GetDailySummary(int userId, DateTime date)
        {
            var user = DataAccessFactory.User().Get(userId);
            if (user == null) return null;

            var logs = DataAccessFactory.UserMealLog().GetByDate(userId, date);

            var totalCalories = logs.Sum(l => l.CaloriesSnapshot);
            var totalProtein = logs.Sum(l => l.ProteinSnapshot);
            var totalCarbs = logs.Sum(l => l.CarbsSnapshot);
            var totalFat = logs.Sum(l => l.FatSnapshot);

            int target = (int)Math.Round(CalculateDailyCalorieTarget(user));

            var dto = new DailySummaryDTO
            {
                UserId = userId,
                Date = date.Date,
                TargetCalories = target,
                TotalCaloriesConsumed = totalCalories,
                TotalProtein = totalProtein,
                TotalCarbs = totalCarbs,
                TotalFat = totalFat,
                Logs = mapper.Map<List<UserMealLogDTO>>(logs)
            };

            return dto;
        }
        public static double CalculateDailyCalorieTarget(User user)
        {
            if (user == null) return 2000;
            if (!user.WeightKG.HasValue || !user.HeightCM.HasValue || !user.DateOfBirth.HasValue) return 2000;

            var age = DateTime.Now.Year - user.DateOfBirth.Value.Year;
            var weight = user.WeightKG.Value;
            var height = user.HeightCM.Value;

            double bmr = 10 * weight + 6.25 * height - 5 * age + 5;

            double multiplier = 1.2;
            switch (user.ActivityLevel)
            {
                case ActivityLevel.Sedentary: multiplier = 1.2; break;
                case ActivityLevel.Light: multiplier = 1.375; break;
                case ActivityLevel.Moderate: multiplier = 1.55; break;
                case ActivityLevel.Active: multiplier = 1.725; break;
                case ActivityLevel.VeryActive: multiplier = 1.9; break;
            }

            double daily = bmr * multiplier;
            switch (user.Goal)
            {
                case GoalType.LoseWeight: daily -= 500; break;
                case GoalType.GainMuscle: daily += 500; break;
                default: break;
            }

            return Math.Max(1000, daily);
        }
    }
}
