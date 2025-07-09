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


namespace PRN222_Final.Controllers
{
    public class StaffController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;


        public StaffController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // === LIST USERS ===
        public async Task<IActionResult> Index(string search)
        {
            var users = _context.Users
                .Where(u => u.Role == "STAFF" && !u.IsDeleted);

            if (!string.IsNullOrEmpty(search))
            {
                users = users.Where(u =>
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));
            }

            return View(await users.ToListAsync());
        }


        // === LIST STAFFS ===
        public async Task<IActionResult> Staffs()
        {
            var staffs = await _context.Users
                .Where(u => !u.IsDeleted && u.Role == "STAFF")
                .ToListAsync();
            return View("Index", staffs);
        }

        // === LIST CONSULTANTS ===
        public async Task<IActionResult> Consultants()
        {
            var consultants = await _context.Users
                .Where(u => !u.IsDeleted && u.Role == "CONSULTANT")
                .ToListAsync();
            return View("Index", consultants);
        }

        // === USER DETAILS ===
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(m => m.UserId == id && !m.IsDeleted);
            if (user == null) return NotFound();

            return View(user);
        }

        // === CREATE STAFF ===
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
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Staffs));
            }
            return View("Create", user);
        }

        // === CREATE CONSULTANT ===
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
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Consultants));
            }
            return View("Create", user);
        }

        // === EDIT USER ===
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null || user.IsDeleted) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, User user)
        {
            if (id != user.UserId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _context.Users.FindAsync(id);
                    if (existingUser == null)
                    {
                        return NotFound();
                    }

                    // Nếu Password không nhập mới -> giữ nguyên
                    if (string.IsNullOrWhiteSpace(user.Password))
                    {
                        user.Password = existingUser.Password;
                    }

                    // Cập nhật các trường
                    _context.Entry(existingUser).CurrentValues.SetValues(user);

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }


        // === DELETE USER ===
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(m => m.UserId == id && !m.IsDeleted);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsDeleted = true;
                _context.Update(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }



        public class BookingHistoryGroupViewModel
        {
            public string UserName { get; set; }
            public DateTime BookingDate { get; set; }
            public List<TestBooking> Bookings { get; set; }
        }




        // === Xem lịch sử đặt xét nghiệm ===
        public async Task<IActionResult> BookingHistory(string searchName, string searchDate)
        {
            var groupedData = await _context.TestBookings
                .Include(tb => tb.User)
                .Include(tb => tb.Staff)
                .Include(tb => tb.TestResults)
                    .ThenInclude(tr => tr.Service)
                .OrderByDescending(tb => tb.BookingDate)
                .ToListAsync();

            if (!string.IsNullOrEmpty(searchName))
            {
                groupedData = groupedData
                    .Where(tb => tb.User.FullName.Contains(searchName, StringComparison.OrdinalIgnoreCase))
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



        // === Gửi kết quả xét nghiệm ===
        [HttpGet]
        public IActionResult SendTestResult(Guid id)
        {
            var results = _context.TestResults
     .Include(r => r.Service) // <--- thêm dòng này
     .Where(r => r.TestBookingId == id)
     .ToList();



            if (!results.Any())
            {
                // Nếu chưa có kết quả nào, bạn có thể thêm mẫu mặc định nếu cần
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
        public async Task<IActionResult> SendTestResultEmail(Guid testBookingId)
        {
            var results = await _context.TestResults
                .Where(r => r.TestBookingId == testBookingId)
                .Include(r => r.Service)
                .ToListAsync();

            if (!results.Any())
            {
                ModelState.AddModelError("", "Không tìm thấy kết quả xét nghiệm để gửi.");
                return RedirectToAction(nameof(BookingHistory));
            }

            var booking = await _context.TestBookings
                .Include(tb => tb.User)
                .FirstOrDefaultAsync(tb => tb.TestBookingId == testBookingId);

            if (booking == null || booking.User == null)
            {
                ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng.");
                return RedirectToAction(nameof(BookingHistory));
            }

            // Chuẩn bị nội dung email
            var toEmail = booking.User.Email;
            var subject = "Your Medical Test Results";

            var bodyBuilder = new System.Text.StringBuilder();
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

            TempData["Success"] = "Test result email has been sent.";
            return RedirectToAction(nameof(BookingHistory));
        }






        private bool UserExists(Guid id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
