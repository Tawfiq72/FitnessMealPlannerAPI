using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class DailySummaryDTO
    {
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public int TargetCalories { get; set; }
        public int TotalCaloriesConsumed { get; set; }
        public double TotalProtein { get; set; }
        public double TotalCarbs { get; set; }
        public double TotalFat { get; set; }
        public double PercentOfTarget => TargetCalories == 0 ? 0 : (TotalCaloriesConsumed * 100.0 / TargetCalories);
        public List<UserMealLogDTO> Logs { get; set; }
    }
}
