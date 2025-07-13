using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
	public interface IPaymentRepository
	{
		Task CreatePaymentAsync(Payment payment);
		Task<Payment> GetPaymentByBookingIdAsync(Guid bookingId);
		Task UpdatePaymentAsync(Payment payment);
		Task<Payment?> GetPaymentByAppointmentIdAsync(Guid appointmentId);
	}
}
