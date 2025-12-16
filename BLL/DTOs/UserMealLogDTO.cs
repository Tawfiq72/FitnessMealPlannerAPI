using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class UserMealLogDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MealId { get; set; }
        public DateTime ConsumedAt { get; set; }
        public double Servings { get; set; }
        public int CaloriesSnapshot { get; set; }
        public double ProteinSnapshot { get; set; }
        public double CarbsSnapshot { get; set; }
        public double FatSnapshot { get; set; }
        public string MealName { get; set; }
        public string MealImageUrl { get; set; }
    }
}
