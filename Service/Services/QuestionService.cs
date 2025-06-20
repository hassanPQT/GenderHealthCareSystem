using BussinessObject;
using Repository.IRepositories;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
	public class QuestionService : IQuestionService
	{
		private readonly IQuestionRepository _questionRepository;
		public QuestionService(IQuestionRepository questionRepository)
		{
			_questionRepository = questionRepository;
		}
		public async Task<Question> CreateQuestionAsync(Question question)
		{
			return await _questionRepository.CreateQuestionAsync(question);
		}

		public async Task<bool> DeleteQuestionAsync(Guid questionId)
		{
			return await _questionRepository.DeleteQuestionAsync(questionId);
		}

		public async Task<List<Question>> GetAllQuestionsAsync()
		{
			return await _questionRepository.GetAllQuestionsAsync();
		}

		public async Task<Question?> GetQuestionByIdAsync(Guid questionId)
		{
			return await _questionRepository.GetQuestionByIdAsync(questionId);
		}

		public async Task<List<Question>> GetQuestionsByConsultantIdAsync(Guid consultantId)
		{
			return await _questionRepository.GetQuestionsByConsultantIdAsync(consultantId);
		}

		public async Task<List<Question>> GetQuestionsByStatusAsync(string status)
		{
			return await _questionRepository.GetQuestionsByStatusAsync(status);
		}

		public async Task<List<Question>> GetQuestionsByUserIdAsync(Guid userId)
		{
		return await _questionRepository.GetQuestionsByUserIdAsync(userId);
		}

		public async Task<Question> UpdateAsync(Question question)
		{
			return await _questionRepository.UpdateAsync(question);
		}
	}
}
