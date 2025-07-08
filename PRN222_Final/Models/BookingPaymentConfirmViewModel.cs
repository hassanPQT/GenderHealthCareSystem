namespace PRN222_Final.Models
{
	public class BookingPaymentConfirmViewModel
	{
		public Guid BookingId { get; set; }
		public List<BussinessObject.Service> SelectedServices { get; set; }
		public DateTime AppointmentDate { get; set; }
		public string TimeSlot { get; set; }
		public double TotalAmount { get; set; }
		public string Notes { get; set; }
		public string PaymentMethod { get; set; }
	}
}
