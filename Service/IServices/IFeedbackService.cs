using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface IFeedbackService
    {
        Task<List<Feedback>> GetFeedbacksAsync();
        Task<Feedback?> GetFeedbackByIdAsync(Guid id);
        Task AddFeedbackAsync(Feedback feedback);
        Task UpdateFeedbackAsync(Feedback feedback);
        Task DeleteFeedbackAsync(Guid id);
        Task<List<Feedback>> GetFeedbacksByTestBookingIdAsync(Guid testBookingId);
        Task DeleteFeedbacksByTestBookingIdAsync(Guid testBookingId);

    }
}
