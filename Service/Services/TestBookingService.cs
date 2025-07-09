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
    public class TestBookingService : ITestBookingService
    {
        private readonly ITestBookingRepository _testBookingRepository;

        public TestBookingService(ITestBookingRepository testBookingRepository)
        {
            _testBookingRepository = testBookingRepository;
        }

        public async Task<TestBooking> CreateTestBookingAsync(TestBooking testBooking)
        {
            // Validate input
            if (testBooking == null)
                throw new ArgumentNullException(nameof(testBooking));

            if (testBooking.UserId == Guid.Empty)
                throw new ArgumentException("User ID is required");

            if (testBooking.BookingDate == default)
                throw new ArgumentException("Booking date is required");

            if (string.IsNullOrEmpty(testBooking.Status))
                testBooking.Status = "PENDING";

            return await _testBookingRepository.CreateTestBookingAsync(testBooking);
        }

        public async Task<TestBooking> GetTestBookingByIdAsync(Guid testBookingId)
        {
            if (testBookingId == Guid.Empty)
                throw new ArgumentException("Test booking ID is required");

            return await _testBookingRepository.GetTestBookingByIdAsync(testBookingId);
        }

        public async Task<List<TestBooking>> GetTestBookingsByUserIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required");

            return await _testBookingRepository.GetTestBookingsByUserIdAsync(userId);
        }

        public async Task<List<TestBooking>> GetAllTestBookingsAsync()
        {
            return await _testBookingRepository.GetAllTestBookingsAsync();
        }

        public async Task<TestBooking> UpdateTestBookingAsync(TestBooking testBooking)
        {
            if (testBooking == null)
                throw new ArgumentNullException(nameof(testBooking));

            if (testBooking.TestBookingId == Guid.Empty)
                throw new ArgumentException("Test booking ID is required");

            return await _testBookingRepository.UpdateTestBookingAsync(testBooking);
        }

        public async Task<bool> DeleteTestBookingAsync(Guid testBookingId)
        {
            if (testBookingId == Guid.Empty)
                throw new ArgumentException("Test booking ID is required");

            return await _testBookingRepository.DeleteTestBookingAsync(testBookingId);
        }

        public async Task<List<TestBooking>> GetTestBookingsByStatusAsync(string status)
        {
            if (string.IsNullOrEmpty(status))
                throw new ArgumentException("Status is required");

            return await _testBookingRepository.GetTestBookingsByStatusAsync(status);
        }

        public async Task<TestBooking> CreateTestBookingFromBookingAsync(Guid userId, List<Guid> serviceIds, DateTime bookingDate, string note, decimal totalPrice)
        {
            var testBooking = new TestBooking
            {
                TestBookingId = Guid.NewGuid(),
                UserId = userId,
                BookingDate = bookingDate,
                Status = "PENDING",
                Note = note,
                TotalPrice = (double)totalPrice
            };

            return await CreateTestBookingAsync(testBooking);
        }

        public async Task<TestBooking> GetTestBookingWithDetailsAsync(Guid testBookingId)
        {
            if (testBookingId == Guid.Empty)
                throw new ArgumentException("Test booking ID is required");

            return await _testBookingRepository.GetTestBookingWithDetailsAsync(testBookingId);
        }

        public async Task<bool> HasCommentBookingAsync(Guid bookingId)
        {
            return await _testBookingRepository.HasCommentBooking(bookingId);
        }
    }
}
