using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Core.Models
{
    public class Group
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string GroupName { get; set; } = string.Empty;
        public int NumberOfPeople { get; set; }
        [MaxLength(20)]
        public string Status { get; set; } = "Активний";
        [MaxLength(1000)]
        public string TechnicalRequirements { get; set; } = string.Empty;
        public DateTime EventStartTime { get; set; }
        public DateTime EventEndTime { get; set; }
        [ForeignKey("ConferenceHall")]
        public int? ConferenceHallId { get; set; }
        public virtual ConferenceHall? ConferenceHall { get; set; }
        [ForeignKey("OrganizerGuest")]
        public int? OrganizerGuestId { get; set; }
        public virtual Guest? OrganizerGuest { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();
    }
}
