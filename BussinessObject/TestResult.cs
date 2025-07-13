using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class TestResult
    {
        [Key]
        public Guid TestResultId { get; set; }

        public string TestName { get; set; }

        [Required, MaxLength(50)]
        public string? ResultDetail { get; set; }
        [Required]
        public DateTime TestDate { get; set; }

        //[Required]
        public DateTime? SampleReceivedDate { get; set; }
        //[Required]
        public DateTime? ResultDate { get; set; }
        public bool Status { get; set; }


        public Guid ServiceId { get; set; }

        public Guid TestBookingId { get; set; }

        [ForeignKey("TestBookingId")]
        public TestBooking TestBooking { get; set; }


        [ForeignKey("ServiceId")]
        public Service Service { get; set; }

        public ICollection<MedicalHistory> MedicalHistories { get; set; } = new List<MedicalHistory>(); 

    }
}
