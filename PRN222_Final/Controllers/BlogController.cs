using BussinessObject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Model;
using Service.IServices;
using System.Security.Claims;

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

        /// <summary>
        /// Guest/All - View trang chủ, Blog
        /// </summary>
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

        /// <summary>
        /// Admin/Staff/Consultant - Tạo blog mới
        /// </summary>
		[HttpGet]
        [Authorize(Roles = UserRoles.ALL_STAFF)]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
        [Authorize(Roles = UserRoles.ALL_STAFF)]
		public async Task<IActionResult> Create(BlogCreateModel model)
		{

			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
			if (userIdClaim == null)
			{
				ModelState.AddModelError("", "You must be logged in to post a blog.");
				return View(model);
			}

			var userId = Guid.Parse(userIdClaim.Value);

			var blog = new Blog
			{
				BlogId = Guid.NewGuid(),
				Tittle = model.Tittle,
				Content = model.Content,
				PublistDate = DateTime.Now,
				UserId = userId,
				IsActive = true,
			};

			await _blogService.CreateBlogAsync(blog);
			return RedirectToAction("BlogAdmin");
		}

        /// <summary>
        /// Guest/All - Chi tiết blog
        /// </summary>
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

        /// <summary>
        /// Guest/All - Tìm kiếm blog
        /// </summary>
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

        /// <summary>
        /// Admin - Quản lý Blog
        /// </summary>
		[HttpGet]
        [Authorize(Roles = UserRoles.ADMIN)]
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
        /// <summary>
        /// Admin - Xóa blog
        /// </summary>
		[HttpPost]
        [Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _blogService.DeleteBlogAsync(id);
			return RedirectToAction("BlogAdmin");
		}

        /// <summary>
        /// Admin - Chỉnh sửa blog
        /// </summary>
		[HttpGet("Blog/Edit/{id}")]
        [Authorize(Roles = UserRoles.ADMIN)]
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
        [Authorize(Roles = UserRoles.ADMIN)]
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
