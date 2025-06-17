using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Model;
using Service.IServices;
using Service.Services;

namespace PRN222_Final.Controllers
{
	[Route("account")]
	public class AccountController : Controller
	{
		private readonly IUserService _userService;
		private readonly IConfiguration _configuration;
		public AccountController(IUserService userService, IConfiguration configuration)
		{
			_userService = userService;
			_configuration = configuration;
		}
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet("profile/{id}")]
		public async Task<IActionResult> Profile(Guid id)
		{
			var user = await _userService.FindAccountById(id);
			if (user == null) return NotFound();

			var profile = new ProfileModel
			{
				Id = user.UserId,
				FullName = user.FullName,
				Gender = user.Gender,
				Email = user.Email,
				PhoneNumber = user.PhoneNumber,
				Address = user.Address,
				Dob = user.Dob,
				Image = user.Image
			};

			return View("Profile", profile);
		}

		
		[HttpPost("update-profile/{id}")]
		public async Task<IActionResult> UpdateProfile(Guid id, ProfileModel model)
		{
			if (!ModelState.IsValid)
				if (!ModelState.IsValid)
				{
					return View("Profile", model);
				}

			var user = await _userService.FindAccountById(id);
			if (user == null) return NotFound();

			// Nếu có file được upload
			if (model.File != null && model.File.Length > 0)
			{
				// Tạo tên file duy nhất
				var fileName = Guid.NewGuid() + Path.GetExtension(model.File.FileName);
				var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "uploads");

				// Tạo thư mục nếu chưa có
				if (!Directory.Exists(uploadPath))
				{
					Directory.CreateDirectory(uploadPath);
				}

				var filePath = Path.Combine(uploadPath, fileName);
				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await model.File.CopyToAsync(stream);
				}

				user.Image = fileName; 
			}

			user.FullName = model.FullName;
			user.Gender = model.Gender;
			user.Email = model.Email;
			user.PhoneNumber = model.PhoneNumber;
			user.Address = model.Address;
			user.Dob = model.Dob;

			var updatedUser = await _userService.UpdateAccount(user);
			if (updatedUser == null)
			{
				ModelState.AddModelError("", "Failed to update profile.");
				return View("Profile", model);
			}

			return RedirectToAction("Profile", new { id = updatedUser.UserId });
		}


	}
}
