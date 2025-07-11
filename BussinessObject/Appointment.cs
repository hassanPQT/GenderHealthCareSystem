using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public enum Status
    {
        COMPLETE, WAITING_PAYMENT, WAITING_MEETING, CANCEL
    }
    public class Appointment
    {
        [Key]
        [MaxLength(10)]
        public Guid AppointmentId { get; set; }

        public DateOnly AppointmentDate { get; set; }

        [MaxLength(10)]
        public Guid UserId { get; set; }

        public Guid? ConsultantId { get; set; }

        public string Note { get; set; }

        public string MeetingUrl { get; set; }

        public string Status { get; set; } // e.g., Scheduled, Completed, Cancelled



        [ForeignKey("UserId")]
        [InverseProperty("Appointments")]
        public User User { get; set; }



        [ForeignKey("ConsultantId")]
        [InverseProperty("ConsultingAppointments")]
        public User Consultant { get; set; }

        public virtual Payment Payment { get; set; }

		public virtual ICollection<AppointmentSlots> AppointmentSlots { get; set; } = new List<AppointmentSlots>();
	}
}
