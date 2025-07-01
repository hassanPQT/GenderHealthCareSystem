using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class TestBooking
    {
        [Key]
        public Guid TestBookingId { get; set; }
        public Guid UserId { get; set; }
        public Guid? StaffId { get; set; }
        [Required]
        public DateTime BookingDate { get; set; }

        //[Required, MaxLength(10)]
        public string? Status { get; set; }
        [MaxLength(100)]
        public string Note { get; set; }

        public double TotalPrice { get; set; }

        [ForeignKey("UserId")]
        [InverseProperty("TestBookings")]
        public User? User { get; set; }

        [ForeignKey("StaffId")]
        [InverseProperty("HandledTestBookings")]
        public User? Staff { get; set; }
        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

        public virtual Payment? Payment { get; set; } 

        public virtual Feedback? Feedback { get; set; }
    }
}
