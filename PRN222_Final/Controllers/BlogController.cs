using BussinessObject;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Model;
using Service.IServices;

namespace PRN222_Final.Controllers
{
	public class BlogController : Controller
	{
		private readonly IBlogService _blogService;
		private readonly IConfiguration _configuration;
		public BlogController(IBlogService blogService, IConfiguration configuration)
		{
			_blogService = blogService;
			_configuration = configuration;
		}

		[HttpGet]
		public async Task<IActionResult> GetBlog(int page = 1)
		{
			int pageSize = 6;

			var (blogs, totalCount) = await _blogService.GetPagedBlogsAsync(page, pageSize);

			var blogModels = blogs.Select(b => new BlogModel
			{
				BlogId = b.BlogId,
				Tittle = b.Tittle,
				Content = b.Content,
				PublistDate = b.PublistDate,
				Author = b.User
			}).ToList();

			ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
			ViewBag.CurrentPage = page;

			return View(blogModels); 
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(BlogCreateModel model)
		{
			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values.SelectMany(v => v.Errors);
				foreach (var error in errors)
				{
					Console.WriteLine(error.ErrorMessage); // Hoặc log ra file
				}
				return View(model);
			}

			var blog = new Blog
			{
				BlogId = Guid.NewGuid(),
				Tittle = model.Tittle,
				Content = model.Content,
				PublistDate = DateTime.Now,
				//UserId = GetCurrentUserId(), // Nếu có login
				UserId = new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
				IsActive = true,
			};

			await _blogService.CreateBlogAsync(blog);
			return RedirectToAction("BlogAdmin");
		}

		[HttpGet("Blog/Detail/{id}")]
		public async Task<IActionResult> Detail(Guid id)
		{
			var blog = await _blogService.GetBlogByIdAsync(id);
			if (blog == null)
				return NotFound();

			if (blog == null)
			{
				return NotFound(); // hoặc return View("NotFound");
			}

			var model = new BlogModel
			{
				BlogId = blog.BlogId,
				Tittle = blog.Tittle,
				Content = blog.Content,
				PublistDate = blog.PublistDate,
				Author = blog.User,
				IsActive = blog.IsActive
			};

			return View("Detail", model); // View.cshtml tương ứng
		}

		[HttpGet("Blog/Search")]
		public async Task<IActionResult> Search(string keyword)
		{
			if (string.IsNullOrWhiteSpace(keyword))
			{
				return RedirectToAction("GetBlog"); // hoặc View rỗng nếu bạn thích
			}

			var blogs = await _blogService.SearchBlogsByTitleAsync(keyword);

			var blogModels = blogs.Select(b => new BlogModel
			{
				BlogId = b.BlogId,
				Tittle = b.Tittle,
				Content = b.Content,
				PublistDate = b.PublistDate,
				Author = b.User
			}).ToList();

			ViewBag.TotalPages = 1;
			ViewBag.CurrentPage = 1;

			return View("GetBlog", blogModels);
		}

		[HttpGet]
		public async Task<IActionResult> BlogAdmin(int page = 1)
		{
			int pageSize = 6;

			var (blogs, totalCount) = await _blogService.GetPagedBlogsAsync(page, pageSize);

			var blogModels = blogs.Select(b => new BlogModel
			{
				BlogId = b.BlogId,
				Tittle = b.Tittle,
				Content = b.Content,
				PublistDate = b.PublistDate,
				Author = b.User
			}).ToList();

			ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
			ViewBag.CurrentPage = page;

			return View(blogModels); 
		}
		[HttpPost]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _blogService.DeleteBlogAsync(id);
			return RedirectToAction("BlogAdmin");
		}

		[HttpGet("Blog/Edit/{id}")]
		public async Task<IActionResult> Edit(Guid id)
		{
			var blog = await _blogService.GetBlogByIdAsync(id);
			if (blog == null)
			{
				return NotFound();
			}

			var model = new BlogCreateModel
			{
				BlogId = blog.BlogId,
				Tittle = blog.Tittle,
				Content = blog.Content
			};

			ViewBag.BlogId = id; // để truyền hidden input trong form
			return View(model);
		}

		[HttpPost("Blog/Edit/{id}")]
		public async Task<IActionResult> Edit(Guid id, BlogCreateModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var existingBlog = await _blogService.GetBlogByIdAsync(id);
			if (existingBlog == null)
			{
				return NotFound();
			}

			existingBlog.Tittle = model.Tittle;
			existingBlog.Content = model.Content;
			existingBlog.PublistDate = DateTime.Now;

			await _blogService.UpdateBlogAsync(existingBlog);

			return RedirectToAction("BlogAdmin");
		}
	}
}
