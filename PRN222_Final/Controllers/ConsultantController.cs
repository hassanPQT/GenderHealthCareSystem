using BussinessObject;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Service.IServices;

namespace PRN222_Final.Controllers
{
	public class ConsultantController : Controller
	{
		private readonly IQuestionService _questionService;
		public ConsultantController(IQuestionService questionService)
		{
			_questionService = questionService;
		}
		public IActionResult Index()
		{
			return View();
		}
		[HttpGet]
		public async Task<IActionResult> GetAllQuestions(string status)
		{
			var questions = await _questionService.GetQuestionsByStatusAsync(status);
			ViewBag.Questions = questions;
			ViewBag.Status = status;
			return View("ManageQuestion");
		}

		[HttpPost]
		public async Task<IActionResult> AnswerQuestion(AnswerQuestionDTO request)
		{
			var question = await _questionService.GetQuestionByIdAsync(request.QuestionId);
			if (question != null)
			{
				question.Status = Question.Statuss.ANSWERED.ToString();
				question.Answer = request.Answer;
				question.AnswerDate = DateTime.Now;
				await _questionService.UpdateAsync(question);
			}
			return RedirectToAction("GetAllQuestions", new { status = "Open" });
		}
	}
}
