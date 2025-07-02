using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IServices
{
    public interface IStaffBookingService
    {
        Task<List<TestBooking>> GetBookingsAsync();
        Task<TestBooking?> GetBookingByIdAsync(Guid bookingId);
        Task AddBookingAsync(TestBooking booking);
        Task UpdateBookingAsync(TestBooking updatedBooking);
        Task DeleteBookingAsync(Guid bookingId);
        Task<List<TestBooking>> GetBookingsByStaffIdAsync(Guid staffId);
        Task<TestBooking> GetTestBookingWithDetailsAsync(Guid testBookingId);
        Task<bool> HasCommentBookingAsync(Guid bookingId);
    }
}
