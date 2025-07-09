using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
	public interface IBlogRespository
	{
		Task<IEnumerable<Blog>> GetAllBlogAsync();
		Task<Blog?> GetBlogByIdAsync(Guid id);

		Task<Blog> CreateBlogAsync(Blog blog);

		Task<Blog> UpdateBlogAsync(Blog blog);
		Task<bool> DeleteBlogAsync(Guid id);

		Task<(IEnumerable<Blog> Blogs, int TotalCount)> GetPagedBlogsAsync(int pageNumber = 1, int pageSize = 10);

		Task<IEnumerable<Blog>> SearchBlogsByTitleAsync(string keyword);
	}
}
