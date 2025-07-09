using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{
    public class StaffBookingModels
    {
        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Notes")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string Note { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select at least one service")]
        [Display(Name = "Selected Services")]
        public List<Guid> SelectedServices { get; set; } = new List<Guid>();

        [Required(ErrorMessage = "Please select an appointment date")]
        [Display(Name = "Appointment Date")]
        public DateTime? AppointmentDate { get; set; }

        [Display(Name = "Time Slot")]
        public string SelectedTimeSlot { get; set; } = string.Empty;

        // Control flag for booking creation
        public bool CreateTestBooking { get; set; } = true;

        // Navigation properties (if needed)
        [BindNever]
        public List<BussinessObject.Service> AvailableServices { get; set; } = new List<BussinessObject.Service>();

        // Calculated Properties
        public decimal TotalServiceCost
        {
            get
            {
                return AvailableServices
                    .Where(s => SelectedServices.Contains(s.ServiceId))
                    .Sum(s => (decimal)s.Price);
            }
        }

        // Helper Properties for Dynamic Display
        public List<BussinessObject.Service> GetSelectedServices()
        {
            return AvailableServices?.Where(s => SelectedServices.Contains(s.ServiceId)).ToList() ?? new List<BussinessObject.Service>();
        }

        public string FormattedDateTime
        {
            get
            {
                if (AppointmentDate != null)
                {
                    var dateStr = $"{AppointmentDate:dd/MM/yyyy}";
                    var timeStr = AppointmentDate.Value.ToString("HH:mm");

                    // If time is 00:00, show selected time slot or default message
                    if (timeStr == "00:00")
                    {
                        if (!string.IsNullOrEmpty(SelectedTimeSlot))
                        {
                            return $"{SelectedTimeSlot}, {dateStr}";
                        }
                        return $"{dateStr} (Time will be arranged)";
                    }

                    return $"{timeStr}, {dateStr}";
                }
                return "Not selected";
            }
        }

        // Validation method
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(PhoneNumber) &&
                   SelectedServices.Any() &&
                   AppointmentDate.HasValue;
        }
    }
}
