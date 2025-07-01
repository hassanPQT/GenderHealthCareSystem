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
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _ratingRepository;
        public FeedbackService(IFeedbackRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }
        public async Task<List<Feedback>> GetFeedbacksAsync()
        {
            return await _ratingRepository.GetFeedbacksAsync();
        }
        public async Task<Feedback?> GetFeedbackByIdAsync(Guid id)
        {
            return await _ratingRepository.GetFeedbackByIdAsync(id);
        }
        public async Task AddFeedbackAsync(Feedback feedback)
        {
            await _ratingRepository.AddFeedbackAsync(feedback);
        }
        public async Task UpdateFeedbackAsync(Feedback feedback)
        {
            await _ratingRepository.UpdateFeedbackAsync(feedback);
        }
        public async Task DeleteFeedbackAsync(Guid id)
        {
            await _ratingRepository.DeleteFeedbackAsync(id);
        }
        public async Task<List<Feedback>> GetFeedbacksByUserIdAsync(Guid userId)
        {
            var feedbacks = await _ratingRepository.GetFeedbacksAsync();
            return feedbacks.Where(f => f.UserId == userId).ToList();
        }
        public async Task<List<Feedback>> GetFeedbacksByTestBookingIdAsync(Guid testBookingId)
        {
            var feedbacks = await _ratingRepository.GetFeedbacksAsync();
            return feedbacks.Where(f => f.TestBookingId == testBookingId).ToList();
        }
        public async Task DeleteFeedbacksByTestBookingIdAsync(Guid bookingId)
        {
            await _ratingRepository.DeleteFeedbacksByTestBookingIdAsync(bookingId);
        }
    }
}
