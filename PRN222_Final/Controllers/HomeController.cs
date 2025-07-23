using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Model;
using PRN222_Final.Models;
using Service.IServices;
using Service.Services;
using System.Diagnostics;

namespace PRN222_Final.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;
		private readonly IBlogService _blogService;
		public HomeController(ILogger<HomeController> logger, IUserService userService, IBlogService blogService)
        {
            _logger = logger;
			_userService = userService;
            _blogService = blogService;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var blogsResult = await _blogService.GetPagedBlogsAsync(1, 6);

			var blogModels = blogsResult.Blogs.Select(b => new BlogModel
			{
				BlogId = b.BlogId,
				Tittle = b.Tittle,
				Content = b.Content,
				PublistDate = b.PublistDate,
				Author = b.User,
				imgUrl = b.Image
			}).ToList();

			var consultants = await _userService.GetConsultantsAsync();
			var consultantList = consultants
				.Where(u => u.Role == "CONSULTANT" && !u.IsDeleted)
				.ToList();

			// Combine cả hai vào view model
			var model = new HomePageViewModel
			{
				Blogs = blogModels,
				Consultants = consultantList
			};

			return View(model);
		}
        //public async Task<IActionResult> Index()
        //{
        //    // Lấy danh sách các Consultant
        //    var consultants = await _userService.GetConsultantsAsync();
        //    var consultantList = consultants
        //        .Where(u => u.Role == "CONSULTANT" && !u.IsDeleted)
        //        .ToList();

        //    return View(consultantList); // Truyền danh sách Consultant sang View
        //}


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
