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
    public class StaffBookingService : IStaffBookingService
    {
        private readonly IStaffBookingRepository _bookingRepository;
        public StaffBookingService(IStaffBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }
        public async Task<List<TestBooking>> GetBookingsAsync()
        {
            return await _bookingRepository.GetBookingsAsync();
        }
        public async Task<TestBooking?> GetBookingByIdAsync(Guid bookingId)
        {
            return await _bookingRepository.GetBookingByIdAsync(bookingId);
        }
        public async Task AddBookingAsync(TestBooking booking)
        {
            await _bookingRepository.AddBookingAsync(booking);
        }
        public async Task UpdateBookingAsync(TestBooking updatedBooking)
        {
            await _bookingRepository.UpdateBookingAsync(updatedBooking);
        }
        public async Task DeleteBookingAsync(Guid bookingId)
        {
            await _bookingRepository.DeleteBookingAsync(bookingId);
        }
        public async Task<List<TestBooking>> GetBookingsByStaffIdAsync(Guid staffId)
        {
            return await _bookingRepository.GetBookingsByStaffIdAsync(staffId);
        }
        public async Task<TestBooking> GetTestBookingWithDetailsAsync(Guid testBookingId)
        {
            return await _bookingRepository.GetBookingWithDetailsAsync(testBookingId);
        }
        public async Task<bool> HasCommentBookingAsync(Guid bookingId)
        {
            return await _bookingRepository.HasCommentBooking(bookingId);
        }
    }
}
