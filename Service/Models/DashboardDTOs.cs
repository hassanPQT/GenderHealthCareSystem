namespace Service.Models
{
    public class DashboardDataDTO
    {
        public List<TestCountDTO> TestCounts { get; set; } = new();
        public List<RatingDTO> RatingStats { get; set; } = new();
        public List<AgeGroupStatDTO> AgeGroupStats { get; set; } = new();
        public List<MonthlyRevenueDTO> MonthlyRevenue { get; set; } = new();
        public List<YearlyRevenueDTO> YearlyRevenue { get; set; } = new();
        public List<ServicePopularityDTO> ServicePopularity { get; set; } = new();
        public List<UserRegistrationDTO> UserRegistrationTrends { get; set; } = new();
        public DashboardSummaryDTO Summary { get; set; } = new();
    }

    public class TestCountDTO
    {
        public string ServiceName { get; set; } = string.Empty;
        public int TestCount { get; set; }
    }

    public class RatingDTO
    {
        public string ServiceName { get; set; } = string.Empty;
        public double AverageRating { get; set; }
    }

    public class AgeGroupStatDTO
    {
        public string AgeGroup { get; set; } = string.Empty;
        public int UserCount { get; set; }
    }

    public class MonthlyRevenueDTO
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int BookingCount { get; set; }
    }

    public class YearlyRevenueDTO
    {
        public string Year { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int BookingCount { get; set; }
    }

    public class ServicePopularityDTO
    {
        public string ServiceName { get; set; } = string.Empty;
        public int TotalBookings { get; set; }
    }

    public class UserRegistrationDTO
    {
        public string Month { get; set; } = string.Empty;
        public int NewUsers { get; set; }
        public int ActiveUsers { get; set; }
    }

    public class DashboardSummaryDTO
    {
        public int TotalUsers { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
    }
} 