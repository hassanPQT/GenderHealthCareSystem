using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.IServices;
using  PRN222_Final.Models.ViewModels;
using BussinessObject;

namespace PRN222_Final.Controllers
{
    [Authorize(Roles = UserRoles.ADMIN)]
    public class AdminController : Controller
    {
		private readonly IUserService _userService;

		public AdminController(IUserService userService)
		{
			_userService = userService;
		}

        /// <summary>
        /// Admin Dashboard - Quản lý thông tin người dùng
        /// </summary>
		public async Task<IActionResult> Index()
		{
			var viewModel = new AdminViewModel
			{
				StaffList = await _userService.GetStaffsAsync(),          
				ConsultantList = await _userService.GetConsultantsAsync(), 
				UserList = await _userService.GetUsersAsync() 
            };

			return View(viewModel);
		}

	}
}
