using BussinessObject;

namespace PRN222_Final.Models
{
    public class BookingDetailViewModel
    {
        public TestBooking TestBooking { get; set; }
        public List<TestResultDetailModel> TestResults { get; set; } = new List<TestResultDetailModel>();
        public decimal TotalServiceCost { get; set; }
        public decimal BookingFees { get; set; } = 20m;
        public decimal Tax { get; set; } = 18m;
        public decimal Discount { get; set; } = 15m;
        public decimal TotalAmount { get; set; }
        
        public string StatusBadgeClass
        {
            get
            {
                return TestBooking?.Status?.ToLower() switch
                {
                    "pending" => "badge-warning",
                    "confirmed" => "badge-info",
                    "completed" => "badge-success",
                    "cancelled" => "badge-danger",
                    _ => "badge-secondary"
                };
            }
        }
        
        public string FormattedBookingDate
        {
            get
            {
                return TestBooking?.BookingDate.ToString("dd MMM yyyy, HH:mm") ?? "Not specified";
            }
        }
    }
    
    public class TestResultDetailModel
    {
        public Guid TestResultId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public double ServicePrice { get; set; }
        public bool Status { get; set; }
        public DateTime? TestDate { get; set; }
        public DateTime? SampleReceivedDate { get; set; }
        public DateTime? ResultDate { get; set; }
        public string? ResultDetail { get; set; }
        
        public string StatusText
        {
            get
            {
                return Status ? "Completed" : "Pending";
            }
        }
        
        public string StatusBadgeClass
        {
            get
            {
                return Status ? "badge-success" : "badge-warning";
            }
        }
        
        public string FormattedTestDate
        {
            get
            {
                return TestDate?.ToString("dd MMM yyyy") ?? "Not scheduled";
            }
        }
        
        public string FormattedResultDate
        {
            get
            {
                return ResultDate?.ToString("dd MMM yyyy, HH:mm") ?? "Pending";
            }
        }
    }
}
