using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Event_Management_API.Models
{
    public class Attendee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttendeeId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(80, ErrorMessage = "Full name cannot exceed 80 characters")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100)]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20)]
        public string? Phone { get; set; }


        [DataType(DataType.DateTime)]
        public DateTime RegisteredAt { get; set; }

        // Foreign Key
        [ForeignKey("Event")]
        public int EventId { get; set; }

        // Navigation Property
        public Event Event { get; set; }
    }
}
