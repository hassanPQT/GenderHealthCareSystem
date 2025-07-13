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
	public class PaymentService : IPaymentService
	{
		private readonly IPaymentRepository _paymentRepository;

		public PaymentService(IPaymentRepository paymentRepository)
		{
			_paymentRepository = paymentRepository;
		}

		public Task CreatePaymentAsync(Payment payment)
			=> _paymentRepository.CreatePaymentAsync(payment);

		public Task<Payment?> GetPaymentByAppointmentIdAsync(Guid appointmentId)
		    => _paymentRepository.GetPaymentByAppointmentIdAsync(appointmentId);

		public Task<Payment> GetPaymentByBookingIdAsync(Guid bookingId)
			=> _paymentRepository.GetPaymentByBookingIdAsync(bookingId);

		public Task UpdatePaymentAsync(Payment payment)
			=> _paymentRepository.UpdatePaymentAsync(payment);
	}
}
