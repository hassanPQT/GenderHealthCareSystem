using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BussinessObject;
using PRN222_Final.Models;
using Service.IServices;
using System.Security.Claims;
using PRN222_Final.Helpers;

namespace PRN222_Final.Controllers
{
    [Authorize(Roles = UserRoles.ADMIN_OR_CONSULTANT)]
    public class ConsultantController : Controller
	{
		private readonly IUserService _userService;
		private readonly IQuestionService _questionService;
		private readonly CloudinaryStorageHelper _cloudinaryHelper;

		public ConsultantController(
			IUserService userService,
			IQuestionService questionService,
			CloudinaryStorageHelper cloudinaryHelper)
		{
			_userService = userService;
			_questionService = questionService;
			_cloudinaryHelper = cloudinaryHelper;
		}

        /// <summary>
        /// Admin - Quản lí thông tin Tư vấn viên (LIST)
        /// </summary>
        [Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> Index(string? search)
		{
			var consultants = await _userService.GetConsultantsAsync();

			if (!string.IsNullOrWhiteSpace(search))
			{
				string lowered = search.ToLower();
				consultants = consultants
					.Where(u =>
						u.FullName.ToLower().Contains(lowered) ||
						u.Email.ToLower().Contains(lowered))
					.ToList();
			}

			return View(consultants);
		}

        /// <summary>
        /// Admin - Tạo mới Tư vấn viên
        /// </summary>
        [Authorize(Roles = UserRoles.ADMIN)]
		public IActionResult CreateConsultant()
		{
			return View("Create", new User { Role = "CONSULTANT" });
		}

        [HttpPost]
		[ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.ADMIN)]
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
					// Nếu không upload ảnh, set avatar mặc định
					user.Image = "https://res.cloudinary.com/<your-cloud-name>/image/upload/v1/default-avatar.png";
				}

				await _userService.AddConsultantAsync(user);
				return RedirectToAction(nameof(Index));
			}
			return View("Create", user);
		}

        /// <summary>
        /// Admin/Consultant - Xem hồ sơ tư vấn viên
        /// </summary>
		public async Task<IActionResult> Details(Guid? id)
		{
			if (id == null) return NotFound();

			var user = await _userService.GetByIdAsync(id.Value);
			if (user == null || user.IsDeleted || user.Role != "CONSULTANT") return NotFound();

			return View(user);
		}

        /// <summary>
        /// Admin - Chỉnh sửa thông tin tư vấn viên
        /// </summary>
        [Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> Edit(Guid? id)
		{
			if (id == null) return NotFound();

			var user = await _userService.GetByIdAsync(id.Value);
			if (user == null || user.IsDeleted || user.Role != "CONSULTANT") return NotFound();

			return View(user);
		}

        [HttpPost]
		[ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.ADMIN)]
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

				await _userService.UpdateAsync(existingUser);
				return RedirectToAction(nameof(Index));
			}

			user.Image = existingUser.Image;
			return View(user);
		}

        /// <summary>
        /// Admin - Xóa tư vấn viên
        /// </summary>
        [Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> Delete(Guid? id)
		{
			if (id == null) return NotFound();

			var user = await _userService.GetByIdAsync(id.Value);
			if (user == null || user.IsDeleted || user.Role != "CONSULTANT") return NotFound();

			return View(user);
		}

        [HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> DeleteConfirmed(Guid id)
		{
			var user = await _userService.GetByIdAsync(id);
			if (user != null && user.Role == "CONSULTANT")
			{
				await _userService.DeleteAsync(id);
			}
			return RedirectToAction(nameof(Index));
		}

        /// <summary>
        /// Consultant - Trang quản lý câu hỏi
        /// </summary>
        [Authorize(Roles = UserRoles.CONSULTANT)]
		public IActionResult IndexQuestion()
		{
			return View();
		}

        /// <summary>
        /// Consultant - Xem tất cả câu hỏi theo trạng thái
        /// </summary>
        [HttpGet]
        [Authorize(Roles = UserRoles.CONSULTANT)]
		public async Task<IActionResult> GetAllQuestions(string status)
		{
			var questions = await _questionService.GetQuestionsByStatusAsync(status);
			ViewBag.Questions = questions;
			ViewBag.Status = status;
			return View("ManageQuestion");
		}

        /// <summary>
        /// Consultant - Trả lời câu hỏi của khách hàng
        /// </summary>
        [HttpPost]
        [Authorize(Roles = UserRoles.CONSULTANT)]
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
