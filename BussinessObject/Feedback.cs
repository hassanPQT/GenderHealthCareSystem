using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class Feedback
    {
        [Key]
        public Guid FeedbackId { get; set; }
        [Required, MaxLength(50)]
        public string Title { get; set; }
        [Required, MaxLength(100)]
        public string Content { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }
        [Required]
        public DateTime PublishDate { get; set; }
        public Guid UserId { get; set; }

        public Guid TestBookingId { get; set; }

        [ForeignKey("TestBookingId")]
        public TestBooking? TestBooking { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public bool IsActive { get; set; }
    }
}
