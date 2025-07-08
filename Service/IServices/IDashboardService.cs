using Service.Models;

namespace Service.IServices
{
    public interface IDashboardService
    {
        DashboardDataDTO GetDashboardData();
        List<TestCountDTO> GetTestCountsByService();
        List<RatingDTO> GetAverageRatingsByService();
        List<AgeGroupStatDTO> GetAgeGroupStatistics();
        List<MonthlyRevenueDTO> GetMonthlyRevenue();
        List<YearlyRevenueDTO> GetYearlyRevenue();
        List<ServicePopularityDTO> GetServicePopularity();
        List<UserRegistrationDTO> GetUserRegistrationTrends();
        DashboardSummaryDTO GetDashboardSummary();
    }
} 