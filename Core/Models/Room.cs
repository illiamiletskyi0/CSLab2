using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Room
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(10)]
        public string RoomNumber { get; set; } = string.Empty;
        public int Floor { get; set; }
        [MaxLength(30)]
        public string Type { get; set; } = "Стандартний";
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        public int MaxGuests { get; set; }
        [MaxLength(1000)]
        public string Characteristics { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Status { get; set; } = "Вільний";
        public decimal PricePerDay { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();
        public virtual ICollection<Cleaning> Cleanings { get; set; } = new HashSet<Cleaning>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new HashSet<MaintenanceRequest>();
    }
}