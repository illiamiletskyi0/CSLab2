using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(20)]
        public string OperationType { get; set; } = "Оплата проживання";
        public decimal Amount { get; set; }
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = "Карта";
        [MaxLength(10)]
        public string Currency { get; set; } = "UAH";
        [MaxLength(20)]
        public string TransactionStatus { get; set; } = "Очікування";
        public DateTime TransactionTime { get; set; } = DateTime.UtcNow;
        [ForeignKey("Reservation")]
        public int ReservationId { get; set; }
        public virtual Reservation Reservation { get; set; } = null!;
    }
}