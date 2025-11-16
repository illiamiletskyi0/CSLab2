using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string Position { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Status { get; set; } = "Активний";
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Cleaning>? Cleanings { get; set; } = new HashSet<Cleaning>();
        public virtual ICollection<MaintenanceRequest>? MaintenanceRequests { get; set; } = new HashSet<MaintenanceRequest>();
        public virtual ICollection<WorkShift> WorkShifts { get; set; } = new HashSet<WorkShift>();

    }
}
