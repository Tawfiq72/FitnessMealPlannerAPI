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
    internal class IngredientRepo : IRepo<Ingredient, int, Ingredient>
    {
        MealPlannerDbContext db;
        
        internal IngredientRepo()
        {
            db = new MealPlannerDbContext();
        }

        public Ingredient Create(Ingredient obj)
        {
            db.Ingredients.Add(obj);
            return db.SaveChanges() > 0 ? obj : null;
        }

        public bool Delete(int id)
        {
            var item = db.Ingredients.Find(id);
            if (item == null) return false;
            db.Ingredients.Remove(item);
            return db.SaveChanges() > 0;
        }

        public List<Ingredient> Get()
        {
            return db.Ingredients.ToList();
        }

        public Ingredient Get(int id)
        {
            return db.Ingredients.Find(id);
        }

        public Ingredient Update(Ingredient obj, int id)
        {
            var item = db.Ingredients.Find(id);
            if (item != null)
            {
                item.Name = obj.Name;
                item.CaloriesPer100g = obj.CaloriesPer100g;
                item.ProteinPer100g = obj.ProteinPer100g;
                item.CarbsPer100g = obj.CarbsPer100g;
                item.FatPer100g = obj.FatPer100g;

                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                return item;
            }
            return null;

        }
    }
}
