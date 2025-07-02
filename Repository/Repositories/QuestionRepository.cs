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
	public class QuestionRepository : IQuestionRepository
	{
		private readonly AppDbContext _context;
		public QuestionRepository(AppDbContext context)
		{
			_context = context;
		}
		public async Task<Question> CreateQuestionAsync(Question question)
		{
			await _context.Questions.AddAsync(question);
			await _context.SaveChangesAsync();
			return question;
		}

		public async Task<bool> DeleteQuestionAsync(Guid questionId)
		{
			var question = await _context.Questions.FindAsync(questionId);

			if (question == null)
			{
				return false; // Question not found
			}
			question.Status = Statuss.CANCEL.ToString();
			await _context.SaveChangesAsync();
			return true; // Question deleted successfully
		}

		public async Task<List<Question>> GetAllQuestionsAsync()
		{
			return await _context.Questions.ToListAsync();
		}

		public async Task<Question?> GetQuestionByIdAsync(Guid questionId)
		{
			return await _context.Questions.FirstOrDefaultAsync(q => q.QuestionId == questionId);
		}

		public Task<List<Question>> GetQuestionsByConsultantIdAsync(Guid consultantId)
		{
			throw new NotImplementedException();
		}

		public async Task<List<Question>> GetQuestionsByStatusAsync(string status)
		{
			return await _context.Questions.Include(q => q.User)
	.Where(q => q.Status.ToLower() == status.ToLower())
	.ToListAsync();
		}

		public async Task<List<Question>> GetQuestionsByUserIdAsync(Guid userId)
		{
			return await _context.Questions
				.Include(q => q.User)
				.Where(q => q.UserId == userId)
				.ToListAsync();
		}

		public async Task<Question> UpdateAsync(Question question)
		{
			var existingQuestion = await _context.Questions.FindAsync(question.QuestionId);
			if (existingQuestion == null)
			{
				throw new KeyNotFoundException("Question not found");
			}
			existingQuestion.Tittle = question.Tittle;
			existingQuestion.Content = question.Content;
			existingQuestion.Answer = question.Answer;
			existingQuestion.AnswerDate = question.AnswerDate;
			existingQuestion.PublishDate = question.PublishDate;
			existingQuestion.UserId = question.UserId;
			existingQuestion.ConsultantId = question.ConsultantId;
			existingQuestion.Status = question.Status;
			await _context.SaveChangesAsync();
			return existingQuestion;
		}
	}
}
