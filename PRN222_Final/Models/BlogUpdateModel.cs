namespace PRN222_Final.Models
{
	public class BlogUpdateModel
	{
		public Guid BlogId { get; set; }
		public string Tittle { get; set; }
		public string Content { get; set; }
		public DateTime PublistDate { get; set; }
		public IFormFile? Image { get; set; }

		public string? CurrentImageUrl { get; set; }
	}
}
