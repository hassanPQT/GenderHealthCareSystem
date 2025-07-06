using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Repository;

namespace PRN222_Final.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context)
        {
            _context = context;
        }
        public class DashboardDataViewModel
        {
            public List<TestCountViewModel> TestCounts { get; set; }
            public List<RatingViewModel> RatingStats { get; set; }
            public List<AgeGroupStatViewModel> AgeGroupStats { get; set; }
        }
        public IActionResult Index()
        {
            // 1. Số lượng bài test theo Service
            var testCounts = _context.TestResults
                .GroupBy(tr => tr.Service.ServiceName)
                .Select(g => new TestCountViewModel
                {
                    ServiceName = g.Key,
                    TestCount = g.Count()
                }).ToList();

            // 2. Rating trung bình theo Service (join với Feedback)
            var ratingStats = (from tr in _context.TestResults
                               join fb in _context.Feedbacks on tr.TestBookingId equals fb.TestBookingId into fbGroup
                               group new { tr, fbGroup } by tr.Service.ServiceName into g
                               select new RatingViewModel
                               {
                                   ServiceName = g.Key,
                                   AverageRating = g.SelectMany(x => x.fbGroup).Any()
                                       ? g.SelectMany(x => x.fbGroup).Average(fb => fb.Rating)
                                       : 0
                               }).ToList();

            // 3. Thống kê nhóm tuổi
            var today = DateTime.Today;

            var ageGroupStats = _context.Users
                .Where(u => u.Dob.HasValue && !u.IsDeleted)
                .ToList()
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
                .Select(g => new AgeGroupStatViewModel
                {
                    AgeGroup = g.Key,
                    UserCount = g.Count()
                })
                .OrderBy(g => g.AgeGroup)
                .ToList();


            var viewModel = new DashboardDataViewModel
            {
                TestCounts = testCounts,
                RatingStats = ratingStats,
                AgeGroupStats = ageGroupStats
            };

            return View(viewModel);
        }
    }
}
