using BussinessObject;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Service.IServices;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
	public class QuestionController : Controller
	{
		private readonly IQuestionService _questionService;
		private readonly IUserService _userService;
		public QuestionController(IQuestionService questionService, IUserService userService)
		{
			_questionService = questionService;
			_userService = userService;
		}
		public IActionResult Index()
		{
			return View();
		}
		
		[HttpPost]
		public async Task<IActionResult> Create(CreateQuestionDTO request)
		{
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);

			var question = new Question
			{
				Tittle = request.Title,
				Content = request.Content,
				Status = Question.Statuss.OPEN.ToString(),
				PublishDate = DateTime.Now,
				UserId = user.UserId
			};
			var result = await _questionService.CreateQuestionAsync(question);
			return RedirectToAction("UserQuestion");
		}
		[HttpGet]
		public async Task<IActionResult> UserQuestion()
		{
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);
			var questions = await _questionService.GetQuestionsByUserIdAsync(user.UserId);
			ViewBag.Questions = questions;
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> UpdateQuestion(UpdateQuestionDTO request)
		{
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);
			var question = new Question
			{
				QuestionId = request.QuestionId,
				Tittle = request.Title,
				Content = request.Content,
				UserId = user.UserId,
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
