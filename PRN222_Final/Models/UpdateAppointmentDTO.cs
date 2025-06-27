namespace PRN222_Final.Models
{
	public class UpdateAppointmentDTO
	{
		public string AppointmentId { get; set; }
		public string ConsultantId { get; set; }

		public string AppointmentDate { get; set; }

		public List<string> SlotIds { get; set; } = new();

		public string Note { get; set; }
	}
}
