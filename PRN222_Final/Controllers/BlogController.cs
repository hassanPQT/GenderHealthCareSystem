using BussinessObject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Helpers;
using PRN222_Final.Model;
using PRN222_Final.Models;
using Service.IServices;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
	public class BlogController : Controller
	{
		private readonly CloudinaryStorageHelper _cloudinaryHelper;
		private readonly IBlogService _blogService;
		private readonly IConfiguration _configuration;
		public BlogController(IBlogService blogService, IConfiguration configuration, CloudinaryStorageHelper cloudinaryHelper)
		{
			_blogService = blogService;
			_configuration = configuration;
			_cloudinaryHelper = cloudinaryHelper;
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
				Author = b.User,
				imgUrl = b.Image
			}).ToList();

			ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
			ViewBag.CurrentPage = page;

			return View(blogModels); 
		}

        /// <summary>
        /// Admin/Staff/Consultant - Tạo blog mới
        /// </summary>
		[HttpGet]
		[Authorize(Roles = UserRoles.ADMIN)]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> Create(BlogCreateModel model)
		{

			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
			if (userIdClaim == null)
			{
				ModelState.AddModelError("", "You must be logged in to post a blog.");
				return View(model);
			}

			var userId = Guid.Parse(userIdClaim.Value);
			string imageUrl = null;
			if (model.Image != null)
			{
				imageUrl = await _cloudinaryHelper.UploadImage(model.Image);
			}
			var blog = new Blog
			{
				BlogId = Guid.NewGuid(),
				Tittle = model.Tittle,
				Content = model.Content,
				PublistDate = DateTime.Now,
				UserId = userId,
				IsActive = true,
				Image = imageUrl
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
				imgUrl = blog.Image,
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
				imgUrl = b.Image,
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
				imgUrl = b.Image,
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

			var model = new BlogUpdateModel
			{
				BlogId = blog.BlogId,
				Tittle = blog.Tittle,
				Content = blog.Content,
				CurrentImageUrl = blog.Image
			};

			ViewBag.BlogId = id; // để truyền hidden input trong form
			return View(model);
		}

		[HttpPost("Blog/Edit/{id}")]
        [Authorize(Roles = UserRoles.ADMIN)]
		public async Task<IActionResult> Edit(Guid id, BlogUpdateModel model)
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
			existingBlog.Image = model.Image != null ? await _cloudinaryHelper.UploadImage(model.Image) : existingBlog.Image;

			await _blogService.UpdateBlogAsync(existingBlog);

			return RedirectToAction("BlogAdmin");
		}
	}
}
