using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Email { get; set; }         
        public string Name { get; set; }          
        public string Password { get; set; }      
        public DateTime? DateOfBirth { get; set; }
        public double? HeightCM { get; set; }
        public double? WeightKG { get; set; }
        public int ActivityLevel { get; set; }     
        public int Goal { get; set; }  
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
