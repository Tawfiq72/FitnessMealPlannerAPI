using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class UserPreferenceDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string DietType { get; set; }
        public string Allergies { get; set; }
    }
}
