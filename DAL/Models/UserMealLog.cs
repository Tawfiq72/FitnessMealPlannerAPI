using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class UserMealLog
    {
        [Key]
        public int Id { get; set; }

        [Required, ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required, ForeignKey(nameof(Meal))]
        public int MealId { get; set; }
        public DateTime ConsumedAt { get; set; } = DateTime.UtcNow;

        public double Servings { get; set; } = 1;

        public int CaloriesSnapshot { get; set; }
        public double ProteinSnapshot { get; set; }
        public double CarbsSnapshot { get; set; }
        public double FatSnapshot { get; set; }

        public User User { get; set; }

        public Meal Meal { get; set; }
    }
}
