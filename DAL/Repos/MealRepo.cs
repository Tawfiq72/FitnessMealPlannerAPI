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
    internal class MealRepo : IMealRepo
    {
        MealPlannerDbContext db;

        internal MealRepo()
        {
            db = new MealPlannerDbContext();
        }

       public List<Meal> Get()
        {
            return db.Meals.ToList();
        }

        public Meal Get(int id)
        {
            return db.Meals.Find(id);
        }

        public Meal Create(Meal obj)
        {
            db.Meals.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var meal = db.Meals.Find(id);
            if (meal == null) return false;
            db.Meals.Remove(meal);
            db.SaveChanges();
            return true;
        }

            public bool Update(Meal obj, int id)
        {
            var existing = db.Meals.Find(id);
            if (existing == null) return false;

            existing.Name = obj.Name;
            existing.Description = obj.Description;
            existing.Calories = obj.Calories;
            existing.ProteinGrams = obj.ProteinGrams;
            existing.CarbsGrams = obj.CarbsGrams;
            existing.FatGrams = obj.FatGrams;
            existing.ServingSize = obj.ServingSize;
            existing.ServingUnit = obj.ServingUnit;
            existing.ImageUrl = obj.ImageUrl;
            existing.IsPublic = obj.IsPublic;
            existing.MealType = obj.MealType;
            db.Entry(existing).State= EntityState.Modified;

            db.SaveChanges();
            return true;
        }

        Meal IRepo<Meal, int, Meal>.Update(Meal obj, int id)
        {
            throw new NotImplementedException();
        }
    }
}
