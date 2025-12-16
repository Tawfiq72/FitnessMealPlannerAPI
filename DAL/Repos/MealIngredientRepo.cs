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
    internal class MealIngredientRepo : IRepo<MealIngredient, int, MealIngredient>
    {
        MealPlannerDbContext db;

        internal MealIngredientRepo()
        {
            db = new MealPlannerDbContext();
        }

        public MealIngredient Create(MealIngredient obj)
        {
            var meal = db.Meals.Find(obj.MealId);
            var ing = db.Ingredients.Find(obj.IngredientId);
            if (meal == null || ing == null) return null;

            db.MealIngredients.Add(obj);
            return db.SaveChanges() > 0 ? obj : null;
        }

        public bool Delete(int id)
        {
            var item = db.MealIngredients.Find(id);
            if (item == null) return false;
            db.MealIngredients.Remove(item);
            return db.SaveChanges() > 0;
        }

        public List<MealIngredient> Get()
        {
            return db.MealIngredients.Include(mi => mi.Ingredient).Include(mi => mi.Meal).ToList();
        }

        public MealIngredient Get(int id)
        {
            return db.MealIngredients.Find(id);
        }

        public MealIngredient Update(MealIngredient obj, int id)
        {
            var item = db.MealIngredients.Find(id);
            if (item != null)
            {
                item.Quantity = obj.Quantity;
                item.Unit = obj.Unit;
                item.MealId = obj.MealId;
                item.IngredientId = obj.IngredientId;

                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                return item;
            }
            return null;
        }
    }
}
