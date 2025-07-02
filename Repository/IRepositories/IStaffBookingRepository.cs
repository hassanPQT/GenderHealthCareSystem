using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
    public interface IStaffBookingRepository
    {
        Task<List<TestBooking>> GetBookingsAsync();
        Task<TestBooking?> GetBookingByIdAsync(Guid bookingId);
        Task AddBookingAsync(TestBooking testBooking);
        Task UpdateBookingAsync(TestBooking updatedBooking);
        Task DeleteBookingAsync(Guid bookingId);
        Task<List<TestBooking>> GetBookingsByStaffIdAsync(Guid staffId);
        Task<TestBooking?> GetBookingWithDetailsAsync(Guid bookingId);
        Task<bool> HasCommentBooking(Guid bookingId);
    }
}
