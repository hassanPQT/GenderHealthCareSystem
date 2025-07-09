namespace PRN222_Final.Models
{
    public class DashboardDataViewModel
    {
        public List<TestCountViewModel> TestCounts { get; set; }
        public List<RatingViewModel> RatingStats { get; set; }
        public List<AgeGroupStatViewModel> AgeGroupStats { get; set; }
        public List<MonthlyRevenueViewModel> MonthlyRevenue { get; set; }
        public List<YearlyRevenueViewModel> YearlyRevenue { get; set; }
        public List<ServicePopularityViewModel> ServicePopularity { get; set; }
        public List<UserRegistrationViewModel> UserRegistrationTrends { get; set; }
        public DashboardSummaryViewModel Summary { get; set; }
    }
} 