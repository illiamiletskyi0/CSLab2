using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Cleaning
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [MaxLength(40)]
        public string CleaningType { get; set; } = "Очікується";
        public DateTime ScheduledTime { get; set; }
        public DateTime? CompletedTime { get; set; }
        [MaxLength(40)]
        public string Status { get; set; } = "Заплановане";
        [ForeignKey("Housekeeper")]
        public int? HousekeeperId { get; set; }
        public virtual Employee? Housekeeper { get; set; }
        [ForeignKey("Room")]
        public int RoomId { get; set; }
        public virtual Room Room { get; set; } = null!;
    }
}
