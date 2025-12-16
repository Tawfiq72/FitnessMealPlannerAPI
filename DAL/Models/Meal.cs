using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Meal
    {
        [Key]
        public int Id { get; set; }
        [Required,StringLength(50)]
        public string Name { get; set; }
        public string Description { get; set; }
        public int Calories { get; set; }
        public double ProteinGrams { get; set; }
        public double CarbsGrams { get; set; }
        public double FatGrams { get; set; }
        public double ServingSize { get; set; } // e.g., 100
        [MaxLength(20)]
        public string ServingUnit { get; set; } // e.g., "g", "piece"

        [MaxLength(500)]
        public string ImageUrl { get; set; }

        public bool IsPublic { get; set; } = true;
        public MealCategory MealType { get; set; }

        public virtual ICollection<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();
        public virtual ICollection<MealPlanItem> MealPlanItems { get; set; } = new List<MealPlanItem>();
    }
}
