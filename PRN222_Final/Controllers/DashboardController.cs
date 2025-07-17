using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Service.IServices;
using BussinessObject;

namespace PRN222_Final.Controllers
{
    [Authorize(Roles = UserRoles.ADMIN)]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Admin - Dashboard & Report
        /// </summary>
        public IActionResult Index()
        {
            var dashboardDTO = _dashboardService.GetDashboardData();
            
            // Convert DTOs to ViewModels for the MVC layer
            var viewModel = new DashboardDataViewModel
            {
                TestCounts = dashboardDTO.TestCounts.Select(dto => new TestCountViewModel
                {
                    ServiceName = dto.ServiceName,
                    TestCount = dto.TestCount
                }).ToList(),
                RatingStats = dashboardDTO.RatingStats.Select(dto => new RatingViewModel
                {
                    ServiceName = dto.ServiceName,
                    AverageRating = dto.AverageRating
                }).ToList(),
                AgeGroupStats = dashboardDTO.AgeGroupStats.Select(dto => new AgeGroupStatViewModel
                {
                    AgeGroup = dto.AgeGroup,
                    UserCount = dto.UserCount
                }).ToList(),
                MonthlyRevenue = dashboardDTO.MonthlyRevenue.Select(dto => new MonthlyRevenueViewModel
                {
                    Month = dto.Month,
                    Revenue = dto.Revenue,
                    BookingCount = dto.BookingCount
                }).ToList(),
                YearlyRevenue = dashboardDTO.YearlyRevenue.Select(dto => new YearlyRevenueViewModel
                {
                    Year = dto.Year,
                    Revenue = dto.Revenue,
                    BookingCount = dto.BookingCount
                }).ToList(),
                ServicePopularity = dashboardDTO.ServicePopularity.Select(dto => new ServicePopularityViewModel
                {
                    ServiceName = dto.ServiceName,
                    TotalBookings = dto.TotalBookings
                }).ToList(),
                UserRegistrationTrends = dashboardDTO.UserRegistrationTrends.Select(dto => new UserRegistrationViewModel
                {
                    Month = dto.Month,
                    NewUsers = dto.NewUsers,
                    ActiveUsers = dto.ActiveUsers
                }).ToList(),
                Summary = new DashboardSummaryViewModel
                {
                    TotalUsers = dashboardDTO.Summary.TotalUsers,
                    TotalBookings = dashboardDTO.Summary.TotalBookings,
                    TotalRevenue = dashboardDTO.Summary.TotalRevenue,
                    AverageRating = dashboardDTO.Summary.AverageRating
                }
            };
            
            return View(viewModel);
        }

        /// <summary>
        /// Admin - Báo cáo doanh thu theo tháng
        /// </summary>
        public IActionResult RevenueReport()
        {
            var monthlyRevenueDTOs = _dashboardService.GetMonthlyRevenue();
            var monthlyRevenue = monthlyRevenueDTOs.Select(dto => new MonthlyRevenueViewModel
            {
                Month = dto.Month,
                Revenue = dto.Revenue,
                BookingCount = dto.BookingCount
            }).ToList();
            return View(monthlyRevenue);
        }

        /// <summary>
        /// Admin - Báo cáo doanh thu theo năm
        /// </summary>
        public IActionResult YearlyRevenueReport()
        {
            var yearlyRevenueDTOs = _dashboardService.GetYearlyRevenue();
            var yearlyRevenue = yearlyRevenueDTOs.Select(dto => new YearlyRevenueViewModel
            {
                Year = dto.Year,
                Revenue = dto.Revenue,
                BookingCount = dto.BookingCount
            }).ToList();
            return View(yearlyRevenue);
        }

        /// <summary>
        /// Admin - Báo cáo dịch vụ phổ biến
        /// </summary>
        public IActionResult ServiceReport()
        {
            var servicePopularityDTOs = _dashboardService.GetServicePopularity();
            var servicePopularity = servicePopularityDTOs.Select(dto => new ServicePopularityViewModel
            {
                ServiceName = dto.ServiceName,
                TotalBookings = dto.TotalBookings
            }).ToList();
            return View(servicePopularity);
        }

        /// <summary>
        /// Admin - Báo cáo người dùng
        /// </summary>
        public IActionResult UserReport()
        {
            var userTrendsDTOs = _dashboardService.GetUserRegistrationTrends();
            var userTrends = userTrendsDTOs.Select(dto => new UserRegistrationViewModel
            {
                Month = dto.Month,
                NewUsers = dto.NewUsers,
                ActiveUsers = dto.ActiveUsers
            }).ToList();
            return View(userTrends);
        }

        /// <summary>
        /// Admin - Báo cáo tổng quan
        /// </summary>
        public IActionResult SummaryReport()
        {
            var summaryDTO = _dashboardService.GetDashboardSummary();
            var summary = new DashboardSummaryViewModel
            {
                TotalUsers = summaryDTO.TotalUsers,
                TotalBookings = summaryDTO.TotalBookings,
                TotalRevenue = summaryDTO.TotalRevenue,
                AverageRating = summaryDTO.AverageRating
            };
            return View(summary);
        }
    }
}
