using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BussinessObject;
using Repository;
using Microsoft.AspNetCore.Mvc.Rendering;
using Service.IServices;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace PRN222_Final.Controllers
{
    //[Authorize(Roles = UserRoles.ADMIN)]
	public class StaffController : Controller
	{
		private readonly IUserService _userService;
		private readonly ITestBookingService _testBookingService;
		private readonly ITestResultService _testResultService;
		private readonly IEmailService _emailService;

		public StaffController(
			IUserService userService,
			ITestBookingService testBookingService,
			ITestResultService testResultService,
			IEmailService emailService)
		{
			_userService = userService;
			_testBookingService = testBookingService;
			_testResultService = testResultService;
			_emailService = emailService;
		}

        /// <summary>
        /// Admin - Quản lý hồ sơ người dùng
        /// </summary>
		public async Task<IActionResult> Index(string search)
		{
			var users = await _userService.GetStaffsAsync();

			if (!string.IsNullOrEmpty(search))
			{
				users = users.Where(u =>
					u.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
					u.Email.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
			}

			return View(users);
		}

        /// <summary>
        /// Admin - Quản lý danh sách nhân viên
        /// </summary>
		public async Task<IActionResult> Staffs()
		{
			var staffs = await _userService.GetStaffsAsync();
			return View("Index", staffs);
		}

        /// <summary>
        /// Admin - Quản lý danh sách tư vấn viên
        /// </summary>
		public async Task<IActionResult> Consultants()
		{
			var consultants = await _userService.GetConsultantsAsync();
			return View("Index", consultants);
		}

        /// <summary>
        /// Admin - Xem chi tiết người dùng
        /// </summary>
		public async Task<IActionResult> Details(Guid? id)
		{
			if (id == null) return NotFound();

			var user = await _userService.GetByIdAsync(id.Value);
			if (user == null || user.IsDeleted) return NotFound();

			return View(user);
		}

        /// <summary>
        /// Admin - Tạo mới nhân viên
        /// </summary>
		public IActionResult CreateStaff()
		{
			return View("Create", new User { Role = "STAFF" });
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateStaff(User user)
		{
			if (ModelState.IsValid)
			{
				user.UserId = Guid.NewGuid();
				user.Role = "STAFF";
				user.IsDeleted = false;
				await _userService.AddStaffAsync(user);
				return RedirectToAction(nameof(Staffs));
			}
			return View("Create", user);
		}

        /// <summary>
        /// Admin - Tạo mới tư vấn viên
        /// </summary>
		public IActionResult CreateConsultant()
		{
			return View("Create", new User { Role = "CONSULTANT" });
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateConsultant(User user)
		{
			if (ModelState.IsValid)
			{
				user.UserId = Guid.NewGuid();
				user.Role = "CONSULTANT";
				user.IsDeleted = false;
				await _userService.AddConsultantAsync(user);
				return RedirectToAction(nameof(Consultants));
			}
			return View("Create", user);
		}

        /// <summary>
        /// Admin - Chỉnh sửa thông tin người dùng
        /// </summary>
		public async Task<IActionResult> Edit(Guid? id)
		{
			if (id == null) return NotFound();

			var user = await _userService.GetByIdAsync(id.Value);
			if (user == null || user.IsDeleted) return NotFound();

			return View(user);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(Guid id, User user)
		{
			if (id != user.UserId) return NotFound();

			var existingUser = await _userService.GetByIdAsync(id);
			if (existingUser == null || existingUser.IsDeleted)
				return NotFound();

			if (ModelState.IsValid)
			{
				existingUser.FullName = user.FullName;
				existingUser.Email = user.Email;
				existingUser.PhoneNumber = user.PhoneNumber;
				existingUser.Address = user.Address;
				existingUser.Dob = user.Dob;
				existingUser.Gender = user.Gender;

				if (!string.IsNullOrWhiteSpace(user.Password))
				{
					existingUser.Password = user.Password;
				}

				try
				{
					await _userService.UpdateAsync(existingUser);
					return RedirectToAction(nameof(Index));
				}
				catch (DbUpdateConcurrencyException)
				{
					throw;
				}
			}

			return View(user);
		}

        /// <summary>
        /// Admin - Xóa người dùng
        /// </summary>
		public async Task<IActionResult> Delete(Guid? id)
		{
			if (id == null) return NotFound();

			var user = await _userService.GetByIdAsync(id.Value);
			if (user == null || user.IsDeleted) return NotFound();

			return View(user);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(Guid id)
		{
			await _userService.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}

		public class BookingHistoryGroupViewModel
		{
			public string UserName { get; set; }
			public DateTime BookingDate { get; set; }
			public List<TestBooking> Bookings { get; set; }
		}

        /// <summary>
        /// Admin - Quản lý lịch sử đặt xét nghiệm & đặt tư vấn
        /// </summary>
		public async Task<IActionResult> BookingHistory(string searchName, string searchDate)
		{
			var groupedData = await _testBookingService.GetAllTestBookingsAsync();

			if (!string.IsNullOrEmpty(searchName))
			{
				groupedData = groupedData
					.Where(tb => tb.User?.FullName.Contains(searchName, StringComparison.OrdinalIgnoreCase) == true)
					.ToList();
			}

			if (DateTime.TryParse(searchDate, out DateTime parsedDate))
			{
				groupedData = groupedData
					.Where(tb => tb.BookingDate.Date == parsedDate.Date)
					.ToList();
			}

			var grouped = groupedData
				.GroupBy(tb => new { tb.UserId, tb.BookingDate.Date })
				.Select(g => new BookingHistoryGroupViewModel
				{
					UserName = g.First().User.FullName,
					BookingDate = g.Key.Date,
					Bookings = g.ToList()
				})
				.ToList();

			ViewBag.SearchName = searchName;
			ViewBag.SearchDate = searchDate;

			return View(grouped);
		}

        /// <summary>
        /// Admin - Quản lí kết quả xét nghiệm
        /// </summary>
		[HttpGet]
		public async Task<IActionResult> SendTestResult(Guid id)
		{
			var results = (await _testResultService.GetTestResultsByBookingIdAsync(id)).ToList();

			if (!results.Any())
			{
				results.Add(new TestResult
				{
					TestBookingId = id,
					TestDate = DateTime.Now
				});
			}

			ViewBag.TestBookingId = id;

			return View(results);
		}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendTestResultEmail(Guid testBookingId, List<TestResult> testResults)
        {
            // Cập nhật kết quả trước khi gửi
            foreach (var result in testResults)
            {
                var existingResult = await _testResultService.GetTestResultByIdAsync(result.TestResultId);

                if (existingResult != null)
                {
                    existingResult.TestName = result.TestName;
                    existingResult.ResultDetail = result.ResultDetail;
                    existingResult.ResultDate = result.ResultDate;

                    await _testResultService.UpdateTestResultAsync(existingResult);
                }
            }

            var results = (await _testResultService.GetTestResultsByBookingIdAsync(testBookingId)).ToList();

            if (!results.Any())
            {
                ModelState.AddModelError("", "Không tìm thấy kết quả xét nghiệm để gửi.");
                return RedirectToAction(nameof(BookingHistory));
            }

            var booking = await _testBookingService.GetTestBookingByIdAsync(testBookingId);

            if (booking == null || booking.User == null)
            {
                ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng.");
                return RedirectToAction(nameof(BookingHistory));
            }

            // ✅ Cập nhật Status thành DONE
            booking.Status = "DONE";
            await _testBookingService.UpdateTestBookingAsync(booking);

            // Gửi email
            var toEmail = booking.User.Email;
            var subject = "Your Medical Test Results";

            var bodyBuilder = new StringBuilder();
            bodyBuilder.Append($"<h3>Dear {booking.User.FullName},</h3>");
            bodyBuilder.Append("<p>Your test results are ready:</p>");
            foreach (var result in results)
            {
                bodyBuilder.Append("<hr>");
                bodyBuilder.Append($"<p><strong>Test Name:</strong> {result.TestName}</p>");
                bodyBuilder.Append($"<p><strong>Service:</strong> {result.Service?.ServiceName}</p>");
                bodyBuilder.Append($"<p><strong>Details:</strong> {result.ResultDetail}</p>");
                bodyBuilder.Append($"<p><strong>Result Date:</strong> {result.ResultDate:dd/MM/yyyy}</p>");
            }
            bodyBuilder.Append("<p>Thank you for using our service.</p>");

            await _emailService.SendEmailAsync(toEmail, subject, bodyBuilder.ToString());

            TempData["Success"] = "Test result email has been updated, status marked DONE, and sent.";
            return RedirectToAction(nameof(BookingHistory));
        }



    }

}
