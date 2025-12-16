using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class ReminderRepo : IReminderRepo
    {
        MealPlannerDbContext db;

        internal ReminderRepo()
        {
            db = new MealPlannerDbContext();
        }
        public Reminder Create(Reminder obj)
        {
            db.Reminders.Add(obj);
            if (db.SaveChanges() > 0)
                return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var existing = db.Reminders.Find(id);
            if (existing == null) return false;
            db.Reminders.Remove(existing);
            return db.SaveChanges() > 0;
        }

        public List<Reminder> Get()
        {
            var reminders = (from r in db.Reminders.Include("User")
                             select r).ToList();

            return reminders;
        }

        public Reminder Get(int id)
        {
            var reminder = (from r in db.Reminders.Include("User")
                            where r.Id == id
                            select r).FirstOrDefault();

            return reminder;
        }

        public List<Reminder> GetByUser(int userId)
        {
            var reminders = (from r in db.Reminders
                             where r.UserId == userId
                             orderby r.RemindAt descending
                             select r).ToList();

            return reminders;
        }

        public List<Reminder> GetPendingReminders(DateTime currentTime)
        {
            var reminders = (from r in db.Reminders
                             where !r.IsSent && r.RemindAt <= currentTime
                             select r).ToList();

            return reminders;
        }

       

        public bool MarkLatestAsSentForUser(int userId)
        {
            var reminder = (from r in db.Reminders
                            where r.UserId == userId && !r.IsSent
                            orderby r.RemindAt descending
                            select r).FirstOrDefault();

            if (reminder == null)
                return false;

            reminder.IsSent = true;
            db.Entry(reminder).State = EntityState.Modified;
            return db.SaveChanges() > 0;
        }

        public Reminder Update(Reminder obj, int id)
        {
            var existing = db.Reminders.Find(id);
            if (existing == null) return null;
            db.Entry(existing).CurrentValues.SetValues(obj);
            db.Entry(existing).State = EntityState.Modified;
            db.SaveChanges();
            return existing;
        }
    }
}
