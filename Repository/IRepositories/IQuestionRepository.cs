using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
	public interface IQuestionRepository 
	{
		Task<List<Question>> GetAllQuestionsAsync();
		Task<Question?> GetQuestionByIdAsync(Guid questionId);
		Task<Question> CreateQuestionAsync(BussinessObject.Question question);
		Task<Question>UpdateAsync(BussinessObject.Question question);
		Task<bool> DeleteQuestionAsync(Guid questionId);
		Task<List<Question>> GetQuestionsByUserIdAsync(Guid userId);
		Task<List<Question>> GetQuestionsByConsultantIdAsync(Guid consultantId);
		Task<List<Question>> GetQuestionsByStatusAsync(string status);
	}
}
