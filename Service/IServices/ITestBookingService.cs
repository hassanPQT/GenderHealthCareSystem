using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface ITestBookingService
    {
        Task<TestBooking> CreateTestBookingAsync(TestBooking testBooking);
        Task<TestBooking> GetTestBookingByIdAsync(Guid testBookingId);
        Task<TestBooking> GetTestBookingWithDetailsAsync(Guid testBookingId);
        Task<List<TestBooking>> GetTestBookingsByUserIdAsync(Guid userId);
        Task<List<TestBooking>> GetAllTestBookingsAsync();
        Task<TestBooking> UpdateTestBookingAsync(TestBooking testBooking);
        Task<bool> DeleteTestBookingAsync(Guid testBookingId);
        Task<List<TestBooking>> GetTestBookingsByStatusAsync(string status);
        Task<TestBooking> CreateTestBookingFromBookingAsync(Guid userId, List<Guid> serviceIds, DateTime bookingDate, string note, decimal totalPrice);
        Task<bool> HasCommentBookingAsync(Guid bookingId);
    }
}
