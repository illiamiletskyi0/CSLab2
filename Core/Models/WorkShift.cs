using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class WorkShift
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime ShiftDate { get; set; }
        [MaxLength(10)]
        public string ShiftType { get; set; } = "Ранкова";
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        [MaxLength(20)]
        public string Status { get; set; } = "Запланована";
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; } = null!;
        public int? Floor { get; set; }
    }
}
