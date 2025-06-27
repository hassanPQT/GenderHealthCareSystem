using BussinessObject;
using BussinessObject.Enums;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Service.IServices;
using System.Globalization;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
	public class MenstrualCyclesController : Controller
	{
		private readonly IMenstrualCycleService _menstrualCycleService;
		private readonly IConfiguration _configuration;

		public MenstrualCyclesController(IMenstrualCycleService menstrualCycleService, IConfiguration configuration)
		{
			_menstrualCycleService = menstrualCycleService;
			_configuration = configuration;
		}

		public IActionResult Index()
		{
			return View();
		}
		//[HttpGet]
		[HttpGet]
		public async Task<IActionResult> CalendarView(int? year, int? month)
		{
			var now = DateTime.Now;
			int selectedYear = year ?? now.Year;
			int selectedMonth = month ?? now.Month;

			if (selectedYear < 1 || selectedMonth < 1 || selectedMonth > 12)
				return BadRequest("Tháng hoặc năm không hợp lệ.");

			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userId == null) return Unauthorized();

			var latestCycle = await _menstrualCycleService.GetLatestCycleAsync(Guid.Parse(userId));
			if (latestCycle == null)
			{
				ViewBag.Message = "Chưa có dữ liệu chu kỳ.";
				return View();
			}

			_menstrualCycleService.CalculateCycleInfo(latestCycle);

			// Tính toán grid calendar cho tháng đang xem
			var firstOfMonth = new DateTime(selectedYear, selectedMonth, 1);
			var lastOfMonth = new DateTime(selectedYear, selectedMonth, DateTime.DaysInMonth(selectedYear, selectedMonth));

			// Tìm chủ nhật đầu tiên của grid (có thể là cuối tháng trước)
			var startGrid = firstOfMonth.AddDays(-(int)firstOfMonth.DayOfWeek);
			// Tìm thứ 7 cuối cùng của grid (có thể là đầu tháng sau)  
			var endGrid = lastOfMonth.AddDays(6 - (int)lastOfMonth.DayOfWeek);

			// Lấy dữ liệu mở rộng cho toàn bộ grid calendar
			var allDays = _menstrualCycleService.GetExtendedCycleDayTypes(latestCycle, startGrid, endGrid);
			var filteredDays = allDays;

			// Tạo dictionary để View dễ tra cứu
			var daysDictionary = new Dictionary<DateOnly, CycleDayType>();
			foreach (var dayInfo in filteredDays)
			{
				daysDictionary[dayInfo.Date] = dayInfo.DayType;
			}

			// Truyền thông tin cần thiết cho View
			ViewBag.CurrentMonth = $"Tháng {selectedMonth} - {selectedYear}";
			ViewBag.SelectedYear = selectedYear;
			ViewBag.SelectedMonth = selectedMonth;
			ViewBag.StartGrid = startGrid;
			ViewBag.EndGrid = endGrid;
			ViewBag.DaysDictionary = daysDictionary;

			return View(filteredDays);
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateMenstrualCyclesModel cycle)
		{
			if (ModelState.IsValid)
			{
				var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
				if (userIdClaim == null)
				{
					return Unauthorized(); 
				}
				var userId = Guid.Parse(userIdClaim);

				
				var menstrualCycle = new MenstrualCycle
				{
					UserId = userId,
					StartDate = DateOnly.FromDateTime(cycle.StartDate),
					EndDate = DateOnly.FromDateTime(cycle.EndDate),
					PeriodLength = cycle.PeriodLength
				};
				_menstrualCycleService.CalculateCycleInfo(menstrualCycle);
				await _menstrualCycleService.AddAsync(menstrualCycle);
				return RedirectToAction("CalendarView");
			}
			return View(cycle);
		}
	}
}
