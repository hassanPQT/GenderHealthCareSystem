using BussinessObject;

namespace PRN222_Final.Model
{
	public class BlogModel
	{
		public Guid BlogId { get; set; }
		public string Tittle { get; set; }
		public string Content { get; set; }
		public string imgUrl { get; set; }
		public DateTime PublistDate { get; set; }
		public User Author { get; set; }
		public bool IsActive { get; set; }
	}
}
