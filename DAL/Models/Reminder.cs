using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Reminder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }
        
        [MaxLength(200)]
        public string Title { get; set; }

        public string Message { get; set; }

        public DateTime RemindAt { get; set; }

        public bool IsSent { get; set; } = false;

        public virtual User User { get; set; }
    }
}
