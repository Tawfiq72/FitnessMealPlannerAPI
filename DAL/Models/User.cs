using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Email { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public double? HeightCM { get; set; }
        public double? WeightKG { get; set; }
        public ActivityLevel ActivityLevel { get; set; }
        public GoalType Goal { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public virtual UserPreference Preferences { get; set; }
        public virtual ICollection<MealPlan> MealPlans { get; set; } = new List<MealPlan>();
        public virtual ICollection<UserMealLog> UserMealLogs { get; set; } = new List<UserMealLog>();
        public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
        public virtual ICollection<Token> Tokens { get; set; }
    }
}
