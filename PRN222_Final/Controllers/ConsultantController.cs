using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BussinessObject;
using Repository;

namespace PRN222_Final.Controllers
{
    public class ConsultantController : Controller
    {
        private readonly AppDbContext _context;

        public ConsultantController(AppDbContext context)
        {
            _context = context;
        }

        // === LIST CONSULTANTS ===
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Users
                .Where(u => !u.IsDeleted && u.Role == "CONSULTANT");

            if (!string.IsNullOrWhiteSpace(search))
            {
                string lowered = search.ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(lowered) ||
                    u.Email.ToLower().Contains(lowered));
            }

            var consultants = await query.ToListAsync();
            return View(consultants);
        }

        // === CREATE CONSULTANT ===
        public IActionResult CreateConsultant()
        {
            return View("Create", new User { Role = "CONSULTANT" }); // Views/Consultant/Create.cshtml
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
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("Create", user); // ⚠️ sửa ở đây
        }


        // === DETAILS ===
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(m => m.UserId == id && m.Role == "CONSULTANT" && !m.IsDeleted);
            if (user == null) return NotFound();

            return View(user);
        }

        // === EDIT ===
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null || user.IsDeleted || user.Role != "CONSULTANT") return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, User user)
        {
            if (id != user.UserId || user.Role != "CONSULTANT")
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == id);
                    if (existingUser == null || existingUser.IsDeleted || existingUser.Role != "CONSULTANT")
                        return NotFound();

                    // Nếu không nhập mật khẩu mới -> giữ mật khẩu cũ
                    if (string.IsNullOrWhiteSpace(user.Password))
                    {
                        user.Password = existingUser.Password;
                    }

                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Users.Any(u => u.UserId == user.UserId))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }


        // === DELETE ===
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id && u.Role == "CONSULTANT" && !u.IsDeleted);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Role == "CONSULTANT")
            {
                user.IsDeleted = true;
                _context.Update(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
