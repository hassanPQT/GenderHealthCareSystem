using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{
    public class BookingCreateDto
    {
        [Required(ErrorMessage = "Please select at least one service")]
        public List<Guid> SelectedServiceIds { get; set; } = new List<Guid>();
        
        [Required(ErrorMessage = "Please select an appointment date")]
        public DateTime? AppointmentDate { get; set; }
        
        public string? Notes { get; set; }
        public string? ReasonForVisit { get; set; }
        public bool CreateTestBooking { get; set; } = true;
    }
}
