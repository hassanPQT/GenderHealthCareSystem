using Microsoft.AspNetCore.Mvc;
using Service.IServices;
using  PRN222_Final.Models.ViewModels;


namespace PRN222_Final.Controllers
{
    public class AdminController : Controller
    {
		private readonly IUserService _userService;

		public AdminController(IUserService userService)
		{
			_userService = userService;
		}

		public async Task<IActionResult> Index()
		{
			var viewModel = new AdminViewModel
			{
				StaffList = await _userService.GetStaffsAsync(),          // ✅ dùng await
				ConsultantList = await _userService.GetConsultantsAsync(), // ✅ dùng await
				UserList = await _userService.GetUsersAsync() // ✅ dùng await
            };

			return View(viewModel);
		}

	}
}
