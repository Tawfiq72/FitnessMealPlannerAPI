using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;

namespace DAL.Repos
{
    internal class UserRepo : IUserRepo, IAuth
    {
        MealPlannerDbContext db;

        internal UserRepo()
        {
            db = new MealPlannerDbContext();
        }

        public User Authenticate(string email, string passwordHash)
        {
            return db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == passwordHash);
        }

        public User Create(User user)
        {
            if (user.Tokens == null) user.Tokens = new List<Token>();
            if (user.MealPlans == null) user.MealPlans = new List<MealPlan>();
            if (user.UserMealLogs == null) user.UserMealLogs = new List<UserMealLog>();
            if (user.Reminders == null) user.Reminders = new List<Reminder>();

            if (user.CreatedAt == default) user.CreatedAt = DateTime.Now;
            if (user.UpdatedAt == default) user.UpdatedAt = DateTime.Now;

            db.Users.Add(user);
            db.SaveChanges();
            return user;
        }

        public bool Delete(int id)
        {
            var user = db.Users.Find(id);
            if (user == null) return false;

            db.Users.Remove(user);
            return db.SaveChanges() > 0;
        }

        public List<User> Get()
        {
            return db.Users.ToList();
        }

        public User Get(int id)
        {
            return db.Users.Find(id);
        }

        public User Update(User user, int id)
        {
            var existing = db.Users.Find(id);
            if (existing == null) return null;

            if (user.Name != null) existing.Name = user.Name;
            if (user.Email != null) existing.Email = user.Email;
            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
                existing.PasswordHash = user.PasswordHash;

            if (user.WeightKG != null) existing.WeightKG = user.WeightKG;
            if (user.HeightCM != null) existing.HeightCM = user.HeightCM;

            existing.ActivityLevel = user.ActivityLevel;
            existing.Goal = user.Goal;
            existing.UpdatedAt = DateTime.Now;
            db.Entry(existing).State = EntityState.Modified;

            db.SaveChanges();
            return existing;
        }

        public User Get(string email)
        {
            return db.Users.FirstOrDefault(u => u.Email == email);
        }

    }
}
