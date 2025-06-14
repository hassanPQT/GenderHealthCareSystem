using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public enum Statuss
    {
        COMPLETE, PENDING, CANCEL
    }
    public class Payment
    {
        public Guid PaymentId {  get; set; }

        public DateOnly PaymentDate { get; set; }

        public string PaymentMethod { get; set; }

        public double PaymentPrice { get; set; }

        public Guid? TestBookingId { get; set; }

        public Guid? AppointmentId { get; set; }

        public string Status {  get; set; }

        public TestBooking TestBooking { get; set; }

        public Appointment Appointment { get; set; } 
    }
}
