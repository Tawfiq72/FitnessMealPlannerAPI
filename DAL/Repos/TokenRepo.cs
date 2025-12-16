using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DAL.Repos
{
    public class TokenRepo : IRepo<Token, string, Token>
    {
        MealPlannerDbContext db;

        internal TokenRepo()
        {
            db = new MealPlannerDbContext();
        }

        public Token Create(Token obj)
        {
            db.Tokens.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(string id)
        {
            var t = db.Tokens.FirstOrDefault(x => x.Key == id);
            if (t == null) return false;
            db.Tokens.Remove(t);
            return db.SaveChanges() > 0;
        }

        public List<Token> Get()
        {
            return db.Tokens.ToList();
        }

        public Token Get(string key)
        {
            var token = (from t in db.Tokens
                         where t.Key == key
                         select t).FirstOrDefault();
            return token;
        }

        public Token Update(Token obj, int id)
        {
            var existing = (from t in db.Tokens
                            where t.Id == id
                            select t).FirstOrDefault();
            if (existing == null)
                return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.Entry(existing).State = EntityState.Modified;
            db.SaveChanges();

            return existing;
        }
    }
}
