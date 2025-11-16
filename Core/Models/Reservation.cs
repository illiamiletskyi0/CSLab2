using Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Reservation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public DateTime CheckInDate { get; set; }
        [Required]
        public DateTime CheckOutDate { get; set; }
        [MaxLength(20)]
        public string TariffType { get; set; } = "Не гнучкий";
        [MaxLength(20)]
        public string Status { get; set; } = "Активне";
        public int GuestCount { get; set; }
        [MaxLength(500)]
        public string SpecialRequests { get; set; } = string.Empty;
        [MaxLength(50)]
        public string BookingSource { get; set; } = "Онлайн";
        [ForeignKey("Guest")]
        public int GuestId { get; set; }
        public virtual Guest Guest { get; set; } = null!;
        [ForeignKey("Room")]
        public int RoomId { get; set; }
        public virtual Room Room { get; set; } = null!;
        [ForeignKey("Group")]
        public int? GroupId { get; set; }
        public virtual Group? Group { get; set; }
        public virtual ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
        public virtual ICollection<ReservationService> ReservationServices { get; set; } = new HashSet<ReservationService>();
    }
}