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
    public class StaffBookingRepository : IStaffBookingRepository
    {
        private readonly AppDbContext _context;
        public StaffBookingRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<TestBooking>> GetBookingsAsync()
        {
            return await _context.TestBookings
            .Include(tb => tb.User)
            .Include(tb => tb.Staff)
            .ToListAsync();
        }

        public async Task<TestBooking?> GetBookingByIdAsync(Guid bookingId)
        {
            return await _context.TestBookings.Include(tb => tb.User)
                .Include(tb => tb.Staff)
                .FirstOrDefaultAsync(tb => tb.TestBookingId == bookingId);
        }
        public async Task AddBookingAsync(TestBooking booking)
        {
            _context.TestBookings.Add(booking);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateBookingAsync(TestBooking updatedBooking)
        {
            var existingBooking = await GetBookingByIdAsync(updatedBooking.TestBookingId);
            if (existingBooking == null)
            {
                throw new ArgumentException("Booking not found", nameof(updatedBooking.TestBookingId));
            }

            // Update all the properties
            existingBooking.UserId = updatedBooking.UserId;
            existingBooking.StaffId = updatedBooking.StaffId;
            existingBooking.BookingDate = updatedBooking.BookingDate;
            existingBooking.Status = updatedBooking.Status;
            existingBooking.Note = updatedBooking.Note ?? string.Empty;
            existingBooking.TotalPrice = updatedBooking.TotalPrice;

            // If you want to update TestResults as well through navigation property
            if (updatedBooking.TestResults != null && updatedBooking.TestResults.Any())
            {
                // Clear existing collection and add new ones
                existingBooking.TestResults.Clear();
                foreach (var testResult in updatedBooking.TestResults)
                {
                    existingBooking.TestResults.Add(testResult);
                }
            }

            _context.Entry(existingBooking).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        public async Task DeleteBookingAsync(Guid bookingId)
        {
            var existingBooking = await GetBookingByIdAsync(bookingId);
            if (existingBooking != null)
            {
                _context.TestBookings.Remove(existingBooking);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<TestBooking>> GetBookingsByStaffIdAsync(Guid staffId)
        {
            return await _context.TestBookings
                .Where(b => b.StaffId == staffId)
                .ToListAsync();
        }

        public async Task<TestBooking> GetBookingWithDetailsAsync(Guid id)
        {
            return await _context.TestBookings
                .Include(tb => tb.User)
                .Include(tb => tb.Staff)
                .Include(tb => tb.Payment)
                .Include(tb => tb.TestResults)
                    .ThenInclude(tr => tr.Service)
                .FirstOrDefaultAsync(tb => tb.TestBookingId == id);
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
