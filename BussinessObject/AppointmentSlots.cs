using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
	public class AppointmentSlots
	{
		public Guid AppointmentId { get; set; }

		public Guid SlotId { get; set; }

		public Appointment Appointment { get; set; }

		public Slot Slot { get; set; }
	}
}
