using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BussinessObject;
using Repository;
using PRN222_Final.Models;
using Service.IServices;
using System.Security.Claims;
using PRN222_Final.Helpers;

namespace PRN222_Final.Controllers
{
    public class ConsultantController : Controller
    {
        private readonly AppDbContext _context;
		private readonly IQuestionService _questionService;
		private readonly IUserService _userService;
        private readonly CloudinaryStorageHelper _cloudinaryHelper;

        // Constructor injection

        public ConsultantController(AppDbContext context, IQuestionService questionService, IUserService userService, CloudinaryStorageHelper cloudinaryHelper)
        {
            _context = context;
            _questionService = questionService;
            _userService = userService;
            _cloudinaryHelper = cloudinaryHelper;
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
        public async Task<IActionResult> CreateConsultant(User user, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                user.UserId = Guid.NewGuid();
                user.Role = "CONSULTANT";
                user.IsDeleted = false;

                // Upload ảnh lên Cloudinary
                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        var imageUrl = await _cloudinaryHelper.UploadImage(imageFile);
                        Console.WriteLine("Cloudinary URL: " + imageUrl);
                        user.Image = imageUrl; // Lưu URL Cloudinary vào DB
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Image upload failed: {ex.Message}");
                        return View("Create", user);
                    }
                }
                else
                {
                    // Nếu không upload ảnh, set avatar mặc định (có thể là link ảnh mặc định Cloudinary)
                    user.Image = "https://res.cloudinary.com/<your-cloud-name>/image/upload/v1/default-avatar.png";
                }

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("Create", user);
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
		public async Task<IActionResult> Edit(Guid id, User user, IFormFile? avatarFile)
		{
			if (id != user.UserId) return NotFound();

			var existingUser = await _userService.GetByIdAsync(id);

			if (existingUser == null || existingUser.IsDeleted || existingUser.Role != "CONSULTANT")
				return NotFound();

			if (ModelState.IsValid)
			{
				existingUser.FullName = user.FullName;
				existingUser.Email = user.Email;
				existingUser.PhoneNumber = user.PhoneNumber;
				existingUser.Address = user.Address;
				existingUser.Dob = user.Dob;
				existingUser.Degree = user.Degree;
				existingUser.PricePerHour = user.PricePerHour;
				existingUser.Gender = user.Gender;

				if (!string.IsNullOrWhiteSpace(user.Password))
				{
					existingUser.Password = user.Password;
				}


				if (avatarFile != null && avatarFile.Length > 0)
				{
					try
					{
						var imageUrl = await _cloudinaryHelper.UploadImage(avatarFile);
						existingUser.Image = imageUrl;
					}
					catch (Exception ex)
					{
						ModelState.AddModelError("", $"Image upload failed: {ex.Message}");
						return View(existingUser);
					}
				}

				try
				{
					await _userService.UpdateAsync(existingUser); 

					await _userService.UpdateAsync(existingUser); 
					return RedirectToAction(nameof(Index));
				}
				catch (DbUpdateConcurrencyException)
				{
					throw;
				}
			}



			user.Image = existingUser.Image;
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
        public  IActionResult IndexQuestion()
        {
            return View();
        }

		[HttpGet]
		public async Task<IActionResult> GetAllQuestions(string status)
		{
			var questions = await _questionService.GetQuestionsByStatusAsync(status);
			ViewBag.Questions = questions;
			ViewBag.Status = status;
			return View("ManageQuestion");
		}

		[HttpPost]
		public async Task<IActionResult> AnswerQuestion(AnswerQuestionDTO request)
		{
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var consultant = await _userService.GetUserByEmail(email);
			var question = await _questionService.GetQuestionByIdAsync(request.QuestionId);
			if (question != null)
			{
				question.ConsultantId = consultant.UserId;
				question.Status = Question.Statuss.ANSWERED.ToString();
				question.Answer = request.Answer;
				question.AnswerDate = DateTime.Now;
				await _questionService.UpdateAsync(question);
			}
			return RedirectToAction("GetAllQuestions", new { status = "Open" });
		}
	}
}
