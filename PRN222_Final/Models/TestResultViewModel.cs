using BussinessObject;
using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{
    // Simple TestResult entity (you might need to add this to your BussinessObject project)
    public class TestResult
    {
        public Guid TestResultId { get; set; }
        public Guid TestBookingId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string ResultValue { get; set; } = string.Empty;
        public string? ReferenceRange { get; set; }
        public string? Unit { get; set; }
        public string Status { get; set; } = "NORMAL"; // NORMAL, ABNORMAL, HIGH, LOW
        public string? DoctorNotes { get; set; }
        public DateTime TestDate { get; set; }
        public DateTime ResultDate { get; set; }
    }

    // Simple service interface (you might need to add this to your Service project)
    public interface ITestResultService
    {
        Task<IEnumerable<TestResult>> GetTestResultsByBookingIdAsync(Guid bookingId);
        Task<TestResult?> GetTestResultByIdAsync(Guid id);
        Task<TestResult> CreateTestResultAsync(TestResult testResult);
        Task<TestResult> UpdateTestResultAsync(TestResult testResult);
        Task<bool> DeleteTestResultAsync(Guid id);
    }
    public class TestResultViewModel
    {
        public Guid? TestResultId { get; set; }
        
        [Required]
        public Guid TestBookingId { get; set; }
        
        [Required]
        [Display(Name = "Test Name")]
        public string TestName { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Result Value")]
        public string ResultValue { get; set; } = string.Empty;
        
        [Display(Name = "Reference Range")]
        public string? ReferenceRange { get; set; }
        
        [Display(Name = "Unit")]
        public string? Unit { get; set; }
        
        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "NORMAL"; // NORMAL, ABNORMAL, HIGH, LOW
        
        [Display(Name = "Doctor Notes")]
        public string? DoctorNotes { get; set; }
        
        [Display(Name = "Test Date")]
        public DateTime TestDate { get; set; } = DateTime.Now;
        
        [Display(Name = "Result Date")]
        public DateTime ResultDate { get; set; } = DateTime.Now;
        
        // Navigation properties for display
        public TestBooking? TestBooking { get; set; }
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
        [Display(Name = "Result Value")]
        public string ResultValue { get; set; } = string.Empty;
        
        [Display(Name = "Reference Range")]
        public string? ReferenceRange { get; set; }
        
        [Display(Name = "Unit")]
        public string? Unit { get; set; }
        
        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "NORMAL";
        
        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }

    public class TestResultListViewModel
    {
        public Guid TestBookingId { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public DateTime TestDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<TestResult> TestResults { get; set; } = new List<TestResult>();
        public TestBooking? TestBooking { get; set; }
    }
}
