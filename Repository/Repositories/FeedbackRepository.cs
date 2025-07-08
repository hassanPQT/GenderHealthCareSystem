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
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly AppDbContext _context;
        public FeedbackRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Feedback>> GetFeedbacksAsync()
        {
            return await _context.Feedbacks.Where(f => f.IsActive)
                .Include(f => f.TestBooking)
                .Include(f => f.User)
                .ToListAsync();
        }
        public async Task<Feedback?> GetFeedbackByIdAsync(Guid id)
        {
            return await _context.Feedbacks
                .Include(f => f.TestBooking)
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.FeedbackId == id && f.IsActive);
        }
        public async Task AddFeedbackAsync(Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateFeedbackAsync(Feedback feedback)
        {
            var existingFeedback = await GetFeedbackByIdAsync(feedback.FeedbackId);
            if (existingFeedback == null)
            {
                throw new ArgumentException("Feedback not found", nameof(feedback.FeedbackId));
            }
            _context.Entry(feedback).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        public async Task DeleteFeedbackAsync(Guid id)
        {
            var existingFeedback = await GetFeedbackByIdAsync(id);
            if (existingFeedback != null)
            {
                existingFeedback.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Feedback>> GetFeedbacksByTestBookingIdAsync(Guid testBookingId)
        {
            return await _context.Feedbacks
                .Where(f => f.TestBookingId == testBookingId && f.IsActive)
                .ToListAsync();
        }
        public Task DeleteFeedbacksByTestBookingIdAsync(Guid bookingId)
        {
            var feedbacks = _context.Feedbacks.Where(f => f.TestBookingId == bookingId && f.IsActive);
            foreach (var feedback in feedbacks)
            {
                feedback.IsActive = false;
            }
            return _context.SaveChangesAsync();
        }
    }
}
