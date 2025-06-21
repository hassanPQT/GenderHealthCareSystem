namespace PRN222_Final.Models
{
	public class AnswerQuestionDTO
	{
		public Guid QuestionId { get; set; }

		public string Answer { get; set; }

		public string Title { get; set; }

		public string Content { get; set; }

		public Guid UserId { get; set; }
	}
}
