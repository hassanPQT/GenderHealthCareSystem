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
		private readonly IBlogService _blogService;
		public HomeController(ILogger<HomeController> logger, IBlogService blogService)
        {
            _logger = logger;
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

			var model = new HomePageViewModel
			{
				Blogs = blogModels
			};

			return View(model);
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
