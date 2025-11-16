using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Service
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(100)]
        public string ExecutionTime { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Status { get; set; } = "Доступна";
        public decimal Price { get; set; }
        public virtual ICollection<ReservationService> ReservationServices { get; set; } = new HashSet<ReservationService>();
    }
}