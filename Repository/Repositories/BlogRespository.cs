using BussinessObject;
using Microsoft.EntityFrameworkCore;
using Repository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
	public class BlogRespository : IBlogRespository
	{
		private readonly AppDbContext _context;

		public BlogRespository(AppDbContext context)
		{
			_context = context;
		}
		public async Task<Blog> CreateBlogAsync(Blog blog)
		{
			_context.Blogs.Add(blog);
			await _context.SaveChangesAsync();
			return await _context.Blogs.FirstOrDefaultAsync(b => b.UserId == blog.UserId);
		}

		public async Task<bool> DeleteBlogAsync(Guid id)
		{
			var existingBlog = await _context.Blogs.FirstOrDefaultAsync(b => b.BlogId == id);
			if (existingBlog == null)
			{
				return false;
			}
			existingBlog.IsActive = false;
			_context.Blogs.Update(existingBlog);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<IEnumerable<Blog>> GetAllBlogAsync()
		{
			return await _context.Blogs.Include(b => b.User).ToListAsync();
		}

		public async Task<Blog?> GetBlogByIdAsync(Guid id)
		{
			return await _context.Blogs.Include(b => b.User).FirstOrDefaultAsync(b => b.BlogId == id);
		}

		public async Task<(IEnumerable<Blog> Blogs, int TotalCount)> GetPagedBlogsAsync(int pageNumber = 1, int pageSize = 10)
		{
			var query = _context.Blogs
		.Include(b => b.User)
        .Where(b => b.IsActive)
		.OrderByDescending(b => b.PublistDate);

			int totalCount = await query.CountAsync();

			var blogs = await query
				.Skip((pageNumber - 1) * pageSize)
				.Take(pageSize)
				.ToListAsync();

			return (blogs, totalCount);
		}

		public async Task<IEnumerable<Blog>> SearchBlogsByTitleAsync(string keyword)
		{
			return await _context.Blogs
		.Include(b => b.User)
		.Where(b => b.IsActive && b.Tittle.ToLower().Contains(keyword.ToLower()))
		.OrderByDescending(b => b.PublistDate)
		.ToListAsync();
		}

		public async Task<Blog> UpdateBlogAsync(Blog blog)
		{
			var existingBlog = await _context.Blogs.FirstOrDefaultAsync(b => b.BlogId == blog.BlogId);
			if (existingBlog == null)
			{
				throw new KeyNotFoundException("Blog not found");
			}
			existingBlog.Tittle = blog.Tittle;
			existingBlog.Content = blog.Content;
			existingBlog.Image = blog.Image;
			_context.Blogs.Update(existingBlog);
			await _context.SaveChangesAsync();
			return existingBlog;
		}
	}
}
