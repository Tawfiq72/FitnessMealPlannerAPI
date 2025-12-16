using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class MealDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Calories { get; set; }
        public double ProteinGrams { get; set; }
        public double CarbsGrams { get; set; }
        public double FatGrams { get; set; }
        public double ServingSize { get; set; }
        public string ServingUnit { get; set; }
        public string ImageUrl { get; set; }
        public bool IsPublic { get; set; }
        public MealCategory MealType{ get; set; }   
    }
}
