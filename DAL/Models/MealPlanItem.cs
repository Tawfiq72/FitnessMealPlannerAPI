using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MealPlanItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("MealPlan")]
        public int MealPlanId { get; set; }
        
        

        [Required]
        [ForeignKey("Meal")]
        public int MealId { get; set; }
        [Required]
        public MealCategory MealTime { get; set; }
        public double Servings { get; set; } = 1.0;

        public virtual MealPlan MealPlan { get; set; }
        public virtual Meal Meal { get; set; }
    }
}
