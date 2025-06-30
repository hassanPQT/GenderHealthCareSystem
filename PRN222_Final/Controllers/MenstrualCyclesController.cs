using BussinessObject;
using BussinessObject.Enums;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Helpers;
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
		private readonly IEmailHelper _emailHelper;
		public MenstrualCyclesController(IMenstrualCycleService menstrualCycleService, IConfiguration configuration, IEmailHelper emailHelper)
		{
			_menstrualCycleService = menstrualCycleService;
			_configuration = configuration;
			_emailHelper = emailHelper;
		}

		public IActionResult Index()
		{
			return View();
		}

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

			// Tính toán lại chu kỳ nếu là regular
			_menstrualCycleService.CalculateCycleInfo(latestCycle);

			// Gửi email nếu hôm nay là ngày PillReminder
			if (latestCycle.PillReminder == DateOnly.FromDateTime(now))
			{
				var email = User.FindFirst(ClaimTypes.Email)?.Value;
				if (!string.IsNullOrEmpty(email))
				{
					await _emailHelper.SendEmailAsync(
						email,
						"💊 Nhắc nhở uống thuốc",
						$"<p>Hôm nay ({now:dd/MM/yyyy}) là ngày bạn cần uống thuốc theo chu kỳ. Nhớ đừng quên nhé!</p>"
					);
				}
			}

			// Xác định khoảng ngày hiển thị calendar
			var firstOfMonth = new DateTime(selectedYear, selectedMonth, 1);
			var lastOfMonth = new DateTime(selectedYear, selectedMonth, DateTime.DaysInMonth(selectedYear, selectedMonth));
			var startGrid = firstOfMonth.AddDays(-(int)firstOfMonth.DayOfWeek);
			var endGrid = lastOfMonth.AddDays(6 - (int)lastOfMonth.DayOfWeek);

			// Phân loại regular vs irregular bằng note (VD: "irregular;25-34")
			List<(DateOnly Date, CycleDayType DayType)> allDays;
			if (!string.IsNullOrEmpty(latestCycle.Note) && latestCycle.Note.ToLower().Contains("irregular"))
			{
				// Gọi hàm chu kỳ không đều
				var irregular = _menstrualCycleService.GetIrregularCycleCalendar(latestCycle, startGrid, endGrid);
				allDays = irregular.Select(x => (x.Date, x.DayType)).ToList();
			}
			else
			{
				// Gọi hàm chu kỳ đều
				allDays = _menstrualCycleService.GetExtendedCycleDayTypes(latestCycle, startGrid, endGrid);
			}

			// Map ra Dictionary cho View xử lý
			var daysDictionary = allDays.ToDictionary(x => x.Date, x => x.DayType);

			ViewBag.CurrentMonth = $"Tháng {selectedMonth} - {selectedYear}";
			ViewBag.SelectedYear = selectedYear;
			ViewBag.SelectedMonth = selectedMonth;
			ViewBag.StartGrid = startGrid;
			ViewBag.EndGrid = endGrid;
			ViewBag.DaysDictionary = daysDictionary;

			return View(allDays);
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(CycleInputViewModel model)
		{
			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userIdClaim == null)
			{
				return Unauthorized();
			}
			var userId = Guid.Parse(userIdClaim);

			if (model.CycleType == "regular")
			{
				// Kiểm tra model con valid
				if (!(ModelState["RegularCycle.StartDate"]?.Errors.Count == 0 &&
				 ModelState["RegularCycle.EndDate"]?.Errors.Count == 0 &&
				 ModelState["RegularCycle.PeriodLength"]?.Errors.Count == 0))
				{
					return View(model);
				}

				var cycle = model.RegularCycle;

				var menstrualCycle = new MenstrualCycle
				{
					UserId = userId,
					StartDate = DateOnly.FromDateTime(cycle.StartDate),
					EndDate = DateOnly.FromDateTime(cycle.EndDate),
					PeriodLength = cycle.PeriodLength
				};

				_menstrualCycleService.CalculateCycleInfo(menstrualCycle);
				await _menstrualCycleService.AddAsync(menstrualCycle);
			}
			else if (model.CycleType == "irregular")
			{
				if (!(ModelState["IrregularCycle.StartDate"]?.Errors.Count == 0 &&
				ModelState["IrregularCycle.ShortestCycleLength"]?.Errors.Count == 0 &&
				ModelState["IrregularCycle.LongestCycleLength"]?.Errors.Count == 0 &&
				ModelState["IrregularCycle.PeriodLength"]?.Errors.Count == 0))
				{
					return View(model);
				}

				var cycle = model.IrregularCycle;

				if (cycle.ShortestCycleLength > cycle.LongestCycleLength)
				{
					ModelState.AddModelError("IrregularCycle.ShortestCycleLength", "Shortest cycle cannot be longer than longest cycle.");
					return View(model);
				}

				var menstrualCycle = new MenstrualCycle
				{
					UserId = userId,
					StartDate = DateOnly.FromDateTime(cycle.StartDate),
					PeriodLength = cycle.PeriodLength,
					Note = "irregular"
				};

				_menstrualCycleService.CalculateIrregularCycleInfo(
					menstrualCycle,
					cycle.ShortestCycleLength,
					cycle.LongestCycleLength
				);
				await _menstrualCycleService.AddAsync(menstrualCycle);
			}
			else
			{
				return BadRequest("Invalid cycle type.");
			}

			return RedirectToAction("CalendarView");
		}



	}
}
