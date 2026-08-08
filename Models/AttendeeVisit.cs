using System.ComponentModel.DataAnnotations;

namespace Check_in_Monitoring_System.Models
{
    public class AttendeeVisit
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ticket Number")]
        public string TicketNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Organization")]
        public string Organization { get; set; } = string.Empty;

        [Phone]
        public string ContactNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime CheckInTime { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CheckOutTime { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
    }
}