using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class ReservationService
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [ForeignKey("Reservation")]
        public int ReservationId { get; set; }
        public virtual Reservation Reservation { get; set; } = null!;
        [ForeignKey("Service")]
        public int ServiceId { get; set; }
        public virtual Service Service { get; set; } = null!;
        public DateTime? ServiceDate { get; set; }
        public int Quantity { get; set; } = 1;
    }
}