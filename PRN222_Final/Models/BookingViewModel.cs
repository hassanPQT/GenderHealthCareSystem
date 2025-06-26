using BussinessObject;

namespace PRN222_Final.Models
{
    public class BookingViewModel
    {
        public List<BussinessObject.Service> AvailableServices { get; set; } = new List<BussinessObject.Service>();
        public List<Guid> SelectedServiceIds { get; set; } = new List<Guid>();
        public string AppointmentType { get; set; } = "Clinic"; // Clinic, Video Call, Audio Call, Chat, Home Visit
        public DateTime? AppointmentDate { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        
        // Patient Information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string Symptoms { get; set; } = string.Empty;
        public string ReasonForVisit { get; set; } = string.Empty;
        
        // TestBooking specific properties
        public Guid? UserId { get; set; }
        public string Notes { get; set; } = string.Empty;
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
        
        public decimal BookingFees { get; set; } = 20m;
        public decimal Tax { get; set; } = 18m;
        public decimal Discount { get; set; } = 15m;
        
        public decimal TotalAmount 
        { 
            get 
            {
                return TotalServiceCost + BookingFees + Tax - Discount;
            } 
        }
        
        // Helper Properties for Dynamic Display
        public List<BussinessObject.Service> SelectedServices
        {
            get
            {
                return AvailableServices.Where(s => SelectedServiceIds.Contains(s.ServiceId)).ToList();
            }
        }
        
        public string FormattedDateTime
        {
            get
            {
                if (AppointmentDate != null && StartTime != null && EndTime != null)
                {
                    return $"{StartTime:HH:mm} - {EndTime:HH:mm}, {AppointmentDate:dd MMM yyyy}";
                }
                return "Not selected";
            }
        }
        
        public List<string> AvailableTimeSlots
        {
            get
            {
                var slots = new List<string>();
                // Morning slots (9:00 - 12:00)
                for (int hour = 9; hour < 12; hour++)
                {
                    slots.Add($"{hour:00}:00");
                    slots.Add($"{hour:00}:30");
                }
                // Afternoon slots (12:00 - 15:00)
                for (int hour = 12; hour < 15; hour++)
                {
                    slots.Add($"{hour:00}:00");
                    slots.Add($"{hour:00}:30");
                }
                // Evening slots (15:00 - 18:00)
                for (int hour = 15; hour < 18; hour++)
                {
                    slots.Add($"{hour:00}:00");
                    slots.Add($"{hour:00}:30");
                }
                return slots;
            }
        }
    }
}
