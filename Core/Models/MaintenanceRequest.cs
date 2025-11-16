using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class MaintenanceRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string ProblemDescription { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Priority { get; set; } = "Середній";
        [MaxLength(20)]
        public string Status { get; set; } = "Відкрита";
        public DateTime CreatedTime { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedTime { get; set; }
        [ForeignKey("Room")]
        public int RoomId { get; set; }
        public virtual Room Room { get; set; } = null!;
        [ForeignKey("Technician")]
        public int? TechnicianId { get; set; }
        public virtual Employee? Technician { get; set; }
        [ForeignKey("Guest")]
        public int? GuestId { get; set; }
        public virtual Guest? Guest { get; set; }

    }
}