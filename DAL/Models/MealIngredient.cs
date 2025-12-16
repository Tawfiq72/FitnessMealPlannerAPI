using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MealIngredient
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Meal")]
        public int MealId { get; set; }
        [Required]
        [ForeignKey("Ingredient")]
        public int IngredientId { get; set; }
        public double Quantity { get; set; }
        [MaxLength(20)]
        public string Unit { get; set; } = "g";


        public virtual Meal Meal { get; set; }
        public virtual Ingredient Ingredient { get; set; }
    }
}
