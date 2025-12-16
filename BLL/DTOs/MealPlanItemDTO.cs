using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class MealPlanItemDTO
    {
        public int Id { get; set; }
        public int MealId { get; set; }
        public string MealName { get; set; }
        public string MealTime { get; set; }
        public double Servings { get; set; }
    }
}
