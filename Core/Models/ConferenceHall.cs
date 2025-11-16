using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class ConferenceHall
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string HallName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Equipment { get; set; } = string.Empty;
        public decimal RentalCost { get; set; }
        [MaxLength(20)]
        public string Status { get; set; } = "Вільний";
        public virtual ICollection<Group> Groups { get; set; } = new HashSet<Group>();
    }
}
