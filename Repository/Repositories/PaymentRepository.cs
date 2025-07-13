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
	public class PaymentRepository : IPaymentRepository
	{
		private readonly AppDbContext _context;

		public PaymentRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task CreatePaymentAsync(Payment payment)
		{
			await _context.Payments.AddAsync(payment);
			await _context.SaveChangesAsync();
		}

		public async Task<Payment?> GetPaymentByAppointmentIdAsync(Guid appointmentId)
		{
			return await _context.Payments
			.FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);
		}

		public async Task<Payment> GetPaymentByBookingIdAsync(Guid bookingId)
		{
			return await _context.Payments.FirstOrDefaultAsync(p => p.TestBookingId == bookingId);
		}

		public async Task UpdatePaymentAsync(Payment payment)
		{
			_context.Payments.Update(payment);
			await _context.SaveChangesAsync();
		}
	}
}
