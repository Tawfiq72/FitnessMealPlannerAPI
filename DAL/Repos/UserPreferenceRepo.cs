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
    internal class UserPreferenceRepo : IUserPreferenceRepo
    {
        MealPlannerDbContext db;
        internal UserPreferenceRepo()
        {
            db=new MealPlannerDbContext();
        }

        public UserPreference Create(UserPreference obj)
        {
            db.UserPreferences.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var pref = db.UserPreferences.Find(id);
            if (pref == null) return false;
            db.UserPreferences.Remove(pref);
            return db.SaveChanges() > 0;
        }

        public List<UserPreference> Get()
        {
            return db.UserPreferences.Include(p => p.User).ToList();
        }

        public UserPreference Get(int id)
        {
            return db.UserPreferences.Find(id);
        }

        public UserPreference Update(UserPreference obj, int id)
        {
            var existing = db.UserPreferences.Find(id);
            if (existing == null) return null;

            existing.DietType = obj.DietType;
            existing.Allergies = obj.Allergies;

            db.Entry(existing).State = EntityState.Modified;
            db.SaveChanges();

            return existing;
        }

        public UserPreference GetByUserId(int userId)
        {
            return db.UserPreferences.FirstOrDefault(p => p.UserId == userId);
        }
    }
}
