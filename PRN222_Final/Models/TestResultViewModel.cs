using BussinessObject;
using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{   
    public class TestResultViewModel
    {
        public Guid? TestResultId { get; set; }
        
        [Required]
        public Guid TestBookingId { get; set; }
        
        [Required]
        [Display(Name = "Test Name")]
        public string TestName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        [Display(Name = "Result Detail")]
        public string? ResultDetail { get; set; }
        
        [Required]
        [Display(Name = "Test Date")]
        public DateTime TestDate { get; set; } = DateTime.Now;
        
        [Required]
        [Display(Name = "Sample Received Date")]
        public DateTime? SampleReceivedDate { get; set; }
        
        [Required]
        [Display(Name = "Result Date")]
        public DateTime? ResultDate { get; set; }
        
        [Display(Name = "Status")]
        public bool Status { get; set; }
        
        [Required]
        [Display(Name = "Service")]
        public Guid ServiceId { get; set; }
        
        // Navigation properties for display
        public TestBooking? TestBooking { get; set; }
        public BussinessObject.Service? Service { get; set; }
        public string? PatientName { get; set; }
        public string? BookingNumber { get; set; }
    }

    public class TestResultCreateViewModel
    {
        [Required]
        public Guid TestBookingId { get; set; }
        
        public List<TestResultItemViewModel> TestResults { get; set; } = new List<TestResultItemViewModel>();
        
        [Display(Name = "General Doctor Notes")]
        public string? GeneralNotes { get; set; }
        
        // For display purposes
        public TestBooking? TestBooking { get; set; }
        public string? PatientName { get; set; }
        public string? BookingNumber { get; set; }
    }

    public class TestResultItemViewModel
    {
        [Required]
        [Display(Name = "Test Name")]
        public string TestName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        [Display(Name = "Result Detail")]
        public string? ResultDetail { get; set; }
        
        [Required]
        [Display(Name = "Test Date")]
        public DateTime TestDate { get; set; } = DateTime.Now;
        
        [Required]
        [Display(Name = "Sample Received Date")]
        public DateTime? SampleReceivedDate { get; set; }
        
        [Required]
        [Display(Name = "Result Date")]
        public DateTime? ResultDate { get; set; }
        
        [Display(Name = "Status")]
        public bool Status { get; set; }
        
        [Required]
        [Display(Name = "Service")]
        public Guid ServiceId { get; set; }
        
        [Required]
        public Guid TestBookingId { get; set; }
    }

    public class TestResultListViewModel
    {
        public Guid TestBookingId { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public DateTime TestDate { get; set; }
        public DateTime? SampleReceivedDate { get; set; }
        public DateTime? ResultDate { get; set; }
        public bool Status { get; set; }
        public Guid ServiceId { get; set; }
        public List<TestResult> TestResults { get; set; } = new List<TestResult>();
        public TestBooking? TestBooking { get; set; }
        public BussinessObject.Service? Service { get; set; }
    }
}
