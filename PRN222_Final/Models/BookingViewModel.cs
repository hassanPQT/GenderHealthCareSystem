using BussinessObject;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{
    public class BookingViewModel
    {
        // Essential properties used by the controller
        [BindNever]
        public List<BussinessObject.Service> AvailableServices { get; set; } = new List<BussinessObject.Service>();
        
        [Required(ErrorMessage = "Please select at least one service")]
        public List<Guid> SelectedServiceIds { get; set; } = new List<Guid>();
        
        [Required(ErrorMessage = "Please select an appointment date")]
        public DateTime? AppointmentDate { get; set; }
        
        // Selected time slot for the appointment
        public string SelectedTimeSlot { get; set; } = string.Empty;
        
        // Optional notes/comments
        public string Notes { get; set; } = string.Empty;
        public string ReasonForVisit { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "VNPay";

		// Control flag for booking creation
		public bool CreateTestBooking { get; set; } = true;
        
        // Calculated Properties
        public decimal TotalServiceCost 
        { 
            get 
            {
                return AvailableServices
                    .Where(s => SelectedServiceIds.Contains(s.ServiceId))
                    .Sum(s => (decimal)s.Price);
            } 
        }
        
        // Helper Properties for Dynamic Display
        public List<BussinessObject.Service> SelectedServices
        {
            get
            {
                return AvailableServices?.Where(s => SelectedServiceIds.Contains(s.ServiceId)).ToList() ?? new List<BussinessObject.Service>();
            }
        }
        
        public string FormattedDateTime
        {
            get
            {
                if (AppointmentDate != null)
                {
                    var dateStr = $"{AppointmentDate:dd MMM yyyy}";
                    var timeStr = AppointmentDate.Value.ToString("HH:mm");
                    
                    // If time is 00:00, show a default message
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
    }
}
