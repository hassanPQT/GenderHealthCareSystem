using BussinessObject;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Service.IServices;

namespace PRN222_Final.Controllers
{
	public class QuestionController : Controller
	{
		private readonly IQuestionService _questionService;
		public QuestionController(IQuestionService questionService)
		{
			_questionService = questionService;
		}
		public IActionResult Index()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Create(CreateQuestionDTO request)
		{
			var question = new Question
			{
				Tittle = request.Title,
				Content = request.Content,
				Status = Question.Statuss.OPEN.ToString(),
				PublishDate = DateTime.Now,
				UserId = Guid.Parse("2BD04214-D426-49C1-B92C-061CA1057AA2")
			};
			var result = await _questionService.CreateQuestionAsync(question);
			return RedirectToAction("UserQuestion");
		}
		[HttpGet]
		public async Task<IActionResult> UserQuestion()
		{
			var questions = await _questionService.GetQuestionsByUserIdAsync(Guid.Parse("2BD04214-D426-49C1-B92C-061CA1057AA2"));
			ViewBag.Questions = questions;
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> UpdateQuestion(UpdateQuestionDTO request)
		{
			var question = new Question
			{
				QuestionId = request.QuestionId,
				Tittle = request.Title,
				Content = request.Content,
				UserId = Guid.Parse("2BD04214-D426-49C1-B92C-061CA1057AA2"),
				Status = Question.Statuss.OPEN.ToString(),
			};
			var result = await _questionService.UpdateAsync(question);
			return RedirectToAction("UserQuestion");
		}
		[HttpPost]
		public async Task<IActionResult> CancelQuestion(Guid questionId)
		{
			var result = await _questionService.DeleteQuestionAsync(questionId);
			return RedirectToAction("UserQuestion");
		}

	}
}
