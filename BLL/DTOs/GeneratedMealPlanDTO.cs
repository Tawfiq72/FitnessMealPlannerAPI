using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class GeneratedMealPlanDTO
    {
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public double TargetCalories { get; set; }
        public double TotalCalories { get; set; }
        public List<MealDTO> Meals { get; set; }
    }
}
