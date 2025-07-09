using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
    public interface ITestBookingRepository
    {
        Task<TestBooking> CreateTestBookingAsync(TestBooking testBooking);
        Task<TestBooking> GetTestBookingByIdAsync(Guid testBookingId);
        Task<TestBooking> GetTestBookingWithDetailsAsync(Guid testBookingId);
        Task<List<TestBooking>> GetTestBookingsByUserIdAsync(Guid userId);
        Task<List<TestBooking>> GetAllTestBookingsAsync();
        Task<TestBooking> UpdateTestBookingAsync(TestBooking testBooking);
        Task<bool> DeleteTestBookingAsync(Guid testBookingId);
        Task<List<TestBooking>> GetTestBookingsByStatusAsync(string status);
        Task<bool> HasCommentBooking(Guid bookingId);
    }
}
