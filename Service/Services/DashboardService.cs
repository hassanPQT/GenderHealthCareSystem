using Microsoft.EntityFrameworkCore;
using Repository;
using Service.IServices;
using Service.Models;
using System.Globalization;

namespace Service.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public DashboardDataDTO GetDashboardData()
        {
            return new DashboardDataDTO
            {
                TestCounts = GetTestCountsByService(),
                RatingStats = GetAverageRatingsByService(),
                AgeGroupStats = GetAgeGroupStatistics(),
                MonthlyRevenue = GetMonthlyRevenue(),
                YearlyRevenue = GetYearlyRevenue(),
                ServicePopularity = GetServicePopularity(),
                UserRegistrationTrends = GetUserRegistrationTrends(),
                Summary = GetDashboardSummary()
            };
        }

        public List<TestCountDTO> GetTestCountsByService()
        {
            // First get the data from database with proper joins
            var testCountData = _context.TestResults
                .Join(_context.Services, tr => tr.ServiceId, s => s.ServiceId, (tr, s) => new { tr, s })
                .GroupBy(x => x.s.ServiceName)
                .Select(g => new
                {
                    ServiceName = g.Key,
                    TestCount = g.Count()
                })
                .ToList();

            // Then convert to DTO
            var result = testCountData
                .Select(x => new TestCountDTO
                {
                    ServiceName = x.ServiceName,
                    TestCount = x.TestCount
                })
                .ToList();

            return result;
        }

        public List<RatingDTO> GetAverageRatingsByService()
        {
            var serviceBookings = _context.TestResults
                .Include(tr => tr.Service)
                .Select(tr => new
                {
                    tr.Service.ServiceName,
                    tr.TestBookingId
                })
                .Distinct()
                .ToList();

            var feedbacks = _context.Feedbacks
                .Where(fb => fb.IsActive)
                .ToList();

            var result = serviceBookings
                .GroupBy(sb => sb.ServiceName)
                .Select(g =>
                {
                    var relevantFeedbacks = g
                        .Join(feedbacks,
                              sb => sb.TestBookingId,
                              fb => fb.TestBookingId,
                              (sb, fb) => fb.Rating)
                        .ToList();

                    return new RatingDTO
                    {
                        ServiceName = g.Key,
                        AverageRating = relevantFeedbacks.Any() ? relevantFeedbacks.Average() : 0
                    };
                })
                .ToList();

            return result;
        }

        public List<AgeGroupStatDTO> GetAgeGroupStatistics()
        {
            var today = DateTime.Today;

            // First get the data from database
            var users = _context.Users
                .Where(u => u.Dob.HasValue && !u.IsDeleted)
                .Select(u => new { u.Dob })
                .ToList();

            // Then do the age calculation on the client side
            var ageGroups = users
                .Select(u =>
                {
                    int age = today.Year - u.Dob.Value.Year;
                    if (u.Dob.Value > today.AddYears(-age)) age--;
                    return age;
                })
                .GroupBy(age =>
                    age < 18 ? "Under 18" :
                    age <= 25 ? "18–25" :
                    age <= 35 ? "26–35" :
                    age <= 45 ? "36–45" : "Over 45")
                .Select(g => new AgeGroupStatDTO
                {
                    AgeGroup = g.Key,
                    UserCount = g.Count()
                })
                .OrderBy(g => g.AgeGroup)
                .ToList();

            return ageGroups;
        }

        public List<MonthlyRevenueDTO> GetMonthlyRevenue()
        {
            var currentYear = DateTime.Now.Year;
            var startDate = new DateTime(currentYear, 1, 1);
            var endDate = DateTime.Now;

            // First get the data from database
            var monthlyData = _context.TestBookings
                .Where(tb => tb.BookingDate >= startDate && tb.BookingDate <= endDate && tb.Status == "PENDING" || tb.Status == "DONE")
                .GroupBy(tb => new { tb.BookingDate.Year, tb.BookingDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Revenue = g.Sum(tb => tb.TotalPrice),
                    BookingCount = g.Count()
                })
                .ToList();

            // Then format the month names on the client side
            var result = monthlyData
            .OrderBy(g => g.Year)
            .ThenBy(g => g.Month)
            .Select(g => new MonthlyRevenueDTO
            {
                Month = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Month)} {g.Year}",
                Revenue = (decimal)g.Revenue,
                BookingCount = g.BookingCount
            })
            .ToList();


            return result;
        }

        public List<YearlyRevenueDTO> GetYearlyRevenue()
        {
            // Get data for the last 5 years
            var currentYear = DateTime.Now.Year;
            var startYear = currentYear - 4;
            var startDate = new DateTime(startYear, 1, 1);
            var endDate = DateTime.Now;

            // First get the data from database
            var yearlyData = _context.TestBookings
                .Where(tb => tb.BookingDate >= startDate && tb.BookingDate <= endDate && tb.Status == "Completed")
                .GroupBy(tb => tb.BookingDate.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Revenue = g.Sum(tb => tb.TotalPrice),
                    BookingCount = g.Count()
                })
                .ToList();

            // Then format the year data on the client side
            var result = yearlyData
                .Select(g => new YearlyRevenueDTO
                {
                    Year = g.Year.ToString(),
                    Revenue = (decimal)g.Revenue,
                    BookingCount = g.BookingCount
                })
                .OrderBy(x => x.Year)
                .ToList();

            return result;
        }

        public List<ServicePopularityDTO> GetServicePopularity()
        {
            // Get service popularity data with total bookings count
            var serviceData = _context.TestResults
                .Join(_context.Services, tr => tr.ServiceId, s => s.ServiceId, (tr, s) => new { tr, s })
                .GroupBy(x => x.s.ServiceName)
                .Select(g => new ServicePopularityDTO
                {
                    ServiceName = g.Key,
                    TotalBookings = g.Count()
                })
                .OrderByDescending(x => x.TotalBookings)
                .ToList();

            return serviceData;
        }

        public List<UserRegistrationDTO> GetUserRegistrationTrends()
        {
            var currentYear = DateTime.Now.Year;
            var startDate = new DateTime(currentYear, 1, 1);
            var endDate = DateTime.Now;

            // Since User doesn't have CreatedDate, we'll use a simplified approach
            // Get total users and active users for the current period
            var totalUsers = _context.Users.Count(u => !u.IsDeleted);
            var activeUsers = _context.Users
                .Where(u => !u.IsDeleted && u.TestBookings.Any(tb => tb.BookingDate >= startDate && tb.BookingDate <= endDate))
                .Count();

            // Create a simple result for the current month
            var result = new List<UserRegistrationDTO>
            {
                new UserRegistrationDTO
                {
                    Month = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Now.Month)} {DateTime.Now.Year}",
                    NewUsers = totalUsers, // This is a simplified approach since we don't have CreatedDate
                    ActiveUsers = activeUsers
                }
            };

            return result;
        }

        public DashboardSummaryDTO GetDashboardSummary()
        {
            var totalUsers = _context.Users.Count(u => !u.IsDeleted);
            var totalBookings = _context.TestBookings.Count();
            var totalRevenue = (decimal)_context.TestBookings
                .Where(tb => tb.Status == "PENDING" || tb.Status == "DONE")
                .Sum(tb => tb.TotalPrice);
            var averageRating = _context.Feedbacks.Any()
                ? _context.Feedbacks.Average(f => f.Rating)
                : 0;

            return new DashboardSummaryDTO
            {
                TotalUsers = totalUsers,
                TotalBookings = totalBookings,
                TotalRevenue = totalRevenue,
                AverageRating = averageRating
            };
        }
    }
}