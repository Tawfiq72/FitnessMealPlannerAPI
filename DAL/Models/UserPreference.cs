using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class UserPreference
    {
        [Key]
        [ForeignKey("User")]
        public int UserId { get; set; }
        
        [MaxLength(50)]
        public string DietType { get; set; }
        public string Allergies { get; set; }

        public virtual User User { get; set; }
    }
}
