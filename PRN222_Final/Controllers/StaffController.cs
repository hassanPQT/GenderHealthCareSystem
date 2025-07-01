using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BussinessObject;
using Repository;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PRN222_Final.Controllers
{
    public class StaffController : Controller
    {
        private readonly AppDbContext _context;

        public StaffController(AppDbContext context)
        {
            _context = context;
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

        // === Xem lịch sử đặt xét nghiệm ===
        public async Task<IActionResult> BookingHistory()
        {
            var bookings = await _context.TestBookings
                .Include(tb => tb.User)
                .Include(tb => tb.Staff)
                .OrderByDescending(tb => tb.BookingDate)
                .ToListAsync();

            return View("BookingHistory", bookings);
        }

        // === Gửi kết quả xét nghiệm ===
        [HttpGet]
        public IActionResult SendTestResult(Guid id)
        {
            // Tìm TestResult nếu đã tồn tại với TestBookingId
            var result = _context.TestResults
                .FirstOrDefault(r => r.TestBookingId == id);

            if (result == null)
            {
                result = new TestResult
                {
                    TestBookingId = id,
                    TestDate = DateTime.Now
                };
            }

            ViewBag.TestBookingId = id;
            ViewBag.ServiceId = new SelectList(_context.Services.Where(s => s.IsActive), "ServiceId", "ServiceName", result?.ServiceId);

            return View(result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendTestResult(TestResult result)
        {
            if (ModelState.IsValid)
            {
                result.TestResultId = Guid.NewGuid();
                _context.TestResults.Add(result);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(BookingHistory));
            }

            ViewBag.TestBookingId = result.TestBookingId;
            ViewBag.ServiceId = new SelectList(_context.Services.Where(s => s.IsActive), "ServiceId", "ServiceName", result.ServiceId);
            return View(result);
        }



        private bool UserExists(Guid id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
