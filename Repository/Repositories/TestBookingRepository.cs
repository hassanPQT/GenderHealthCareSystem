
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
    public class TestBookingRepository : ITestBookingRepository
    {
        private readonly AppDbContext _context;

        public TestBookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TestBooking> CreateTestBookingAsync(TestBooking testBooking)
        {
            try
            {
                _context.TestBookings.Add(testBooking);
                await _context.SaveChangesAsync();
                return testBooking;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating test booking: {ex.Message}");
            }
        }

        public async Task<TestBooking> GetTestBookingByIdAsync(Guid testBookingId)
        {
            try
            {
                return await _context.TestBookings
                    .Include(tb => tb.User)
                    .Include(tb => tb.Staff)
                    .Include(tb => tb.TestResults)
                    .Include(tb => tb.Payment)
                    .Include(tb => tb.Feedback)
                    .FirstOrDefaultAsync(tb => tb.TestBookingId == testBookingId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving test booking: {ex.Message}");
            }
        }

        public async Task<TestBooking> GetTestBookingWithDetailsAsync(Guid testBookingId)
        {
            try
            {
                return await _context.TestBookings
                    .Include(tb => tb.User)
                    .Include(tb => tb.Staff)
                    .Include(tb => tb.TestResults)
                        .ThenInclude(tr => tr.Service)
                    .Include(tb => tb.Payment)
                    .Include(tb => tb.Feedback)
                    .FirstOrDefaultAsync(tb => tb.TestBookingId == testBookingId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving test booking with details: {ex.Message}");
            }
        }

        public async Task<List<TestBooking>> GetTestBookingsByUserIdAsync(Guid userId)
        {
            try
            {
                return await _context.TestBookings
                    .Include(tb => tb.User)
                    .Include(tb => tb.Staff)
                    .Include(tb => tb.TestResults)
                    .Include(tb => tb.Payment)
                    .Include(tb => tb.Feedback)
                    .Where(tb => tb.UserId == userId)
                    .OrderByDescending(tb => tb.BookingDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving test bookings for user: {ex.Message}");
            }
        }

        public async Task<List<TestBooking>> GetAllTestBookingsAsync()
        {
            try
            {
                return await _context.TestBookings
                    .Include(tb => tb.User)
                    .Include(tb => tb.Staff)
                    .Include(tb => tb.TestResults)
                    .Include(tb => tb.Payment)
                    .Include(tb => tb.Feedback)
                    .OrderByDescending(tb => tb.BookingDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving all test bookings: {ex.Message}");
            }
        }

        public async Task<TestBooking> UpdateTestBookingAsync(TestBooking testBooking)
        {
            try
            {
                _context.TestBookings.Update(testBooking);
                await _context.SaveChangesAsync();
                return testBooking;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating test booking: {ex.Message}");
            }
        }

        public async Task<bool> DeleteTestBookingAsync(Guid testBookingId)
        {
            try
            {
                var testBooking = await _context.TestBookings.FindAsync(testBookingId);
                if (testBooking == null)
                    return false;

                _context.TestBookings.Remove(testBooking);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting test booking: {ex.Message}");
            }
        }

        public async Task<List<TestBooking>> GetTestBookingsByStatusAsync(string status)
        {
            try
            {
                return await _context.TestBookings
                    .Include(tb => tb.User)
                    .Include(tb => tb.Staff)
                    .Include(tb => tb.TestResults)
                    .Include(tb => tb.Payment)
                    .Include(tb => tb.Feedback)
                    .Where(tb => tb.Status == status)
                    .OrderByDescending(tb => tb.BookingDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving test bookings by status: {ex.Message}");
            }
        }

        public async Task<bool> HasCommentBooking(Guid bookingId)
        {
            var booking = await _context.TestBookings
                .Include(tb => tb.Feedback)
                .FirstOrDefaultAsync(tb => tb.TestBookingId == bookingId);
            return booking?.Feedback != null && booking.Feedback.IsActive;
        }
    }
}
