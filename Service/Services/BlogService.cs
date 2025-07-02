using BussinessObject;
using Repository.IRepositories;
using Repository.Repositories;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
	public class BlogService : IBlogService
	{
		private readonly IBlogRespository _blogRepository;

		public BlogService(IBlogRespository blogRepository)
		{
			_blogRepository = blogRepository;
		}

		public async Task<Blog> CreateBlogAsync(Blog blog)
		{
	        return await _blogRepository.CreateBlogAsync(blog);
		}

		public async Task<bool> DeleteBlogAsync(Guid id)
		{
			return await _blogRepository.DeleteBlogAsync(id);
		}

		public async Task<IEnumerable<Blog>> GetAllBlogAsync()
		{
			return await _blogRepository.GetAllBlogAsync();
		}

		public async Task<Blog?> GetBlogByIdAsync(Guid id)
		{
			return await _blogRepository.GetBlogByIdAsync(id);
		}

		public Task<(IEnumerable<Blog> Blogs, int TotalCount)> GetPagedBlogsAsync(int pageNumber = 1, int pageSize = 10)
		{
			return _blogRepository.GetPagedBlogsAsync(pageNumber, pageSize);
		}

		public Task<IEnumerable<Blog>> SearchBlogsByTitleAsync(string keyword)
		{
			return _blogRepository.SearchBlogsByTitleAsync(keyword);
		}

		public async Task<Blog> UpdateBlogAsync(Blog blog)
		{
			return await _blogRepository.UpdateBlogAsync(blog);
		}
	}
}
