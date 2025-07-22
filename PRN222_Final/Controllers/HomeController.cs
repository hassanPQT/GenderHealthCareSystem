using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Model;
using PRN222_Final.Models;
using Service.IServices;
using System.Diagnostics;

namespace PRN222_Final.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;

        public HomeController(ILogger<HomeController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy danh sách các Consultant
            var consultants = await _userService.GetConsultantsAsync();
            var consultantList = consultants
                .Where(u => u.Role == "CONSULTANT" && !u.IsDeleted)
                .ToList();

            return View(consultantList); // Truyền danh sách Consultant sang View
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
