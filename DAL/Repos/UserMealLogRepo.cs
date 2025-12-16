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
    internal class UserMealLogRepo:IUserMealLogRepo
    {
        MealPlannerDbContext db;

        internal UserMealLogRepo()
        {
            db = new MealPlannerDbContext();
        }

        public UserMealLog Create(UserMealLog obj)
        {
            var meal = db.Meals.Find(obj.MealId);
            if (meal == null) return null;

            obj.CaloriesSnapshot = (int)Math.Round(meal.Calories * obj.Servings);
            obj.ProteinSnapshot = meal.ProteinGrams * obj.Servings;
            obj.CarbsSnapshot = meal.CarbsGrams * obj.Servings;
            obj.FatSnapshot = meal.FatGrams * obj.Servings;
            obj.ConsumedAt = obj.ConsumedAt == default(DateTime) ? DateTime.Now : obj.ConsumedAt;

            db.UserMealLogs.Add(obj);
            return db.SaveChanges() > 0 ? obj : null;
        }

        public bool Delete(int id)
        {
            var item = db.UserMealLogs.Find(id);
            if (item == null) return false;
            db.UserMealLogs.Remove(item);
            return db.SaveChanges() > 0;
        }

        public List<UserMealLog> Get()
        {
            var logs = (from l in db.UserMealLogs
                        select l)
                       .Include(l => l.Meal)
                       .Include(l => l.User)
                       .ToList();

            return logs;
        }

        public UserMealLog Get(int id)
        {
            var log = (from l in db.UserMealLogs
                       where l.Id == id
                       select l)
                      .Include(l => l.Meal)
                      .Include(l => l.User)
                      .FirstOrDefault();

            return log;
        }

        public List<UserMealLog> GetByUser(int userId)
        {
            var logs = (from l in db.UserMealLogs
                        where l.UserId == userId
                        orderby l.ConsumedAt descending
                        select l)
                       .Include(l => l.Meal)
                       .ToList();

            return logs;
        }

        public List<UserMealLog> GetByDateRange(int userId, DateTime start, DateTime end)
        {
            var sd = start.Date;
            var ed = end.Date.AddDays(1).AddTicks(-1);

            var logs = (from l in db.UserMealLogs
                        where l.UserId == userId && l.ConsumedAt >= sd && l.ConsumedAt <= ed
                        orderby l.ConsumedAt descending
                        select l)
                       .Include(l => l.Meal)
                       .ToList();

            return logs;
        }

        public List<UserMealLog> GetByDate(int userId, DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1).AddTicks(-1);
            return GetByDateRange(userId, start, end);
        }

        public UserMealLog Update(UserMealLog obj, int id)
        {
            var item = (from l in db.UserMealLogs
                        where l.Id == id
                        select l).FirstOrDefault();

            if (item == null) return null;

            item.Servings = obj.Servings;
            item.ConsumedAt = obj.ConsumedAt;

            var meal = (from m in db.Meals
                        where m.Id == item.MealId
                        select m).FirstOrDefault();

            if (meal != null)
            {
                item.CaloriesSnapshot = (int)Math.Round(meal.Calories * item.Servings);
                item.ProteinSnapshot = meal.ProteinGrams * item.Servings;
                item.CarbsSnapshot = meal.CarbsGrams * item.Servings;
                item.FatSnapshot = meal.FatGrams * item.Servings;
            }

            db.Entry(item).State = EntityState.Modified;
            db.SaveChanges();
            return item;
        }
    }
}
