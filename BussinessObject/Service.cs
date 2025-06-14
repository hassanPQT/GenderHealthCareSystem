using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class Service
    {
        [Key]
        public Guid ServiceId { get; set; }
        [Required, MaxLength(50)]
        public string ServiceName { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        [Required]
        public double Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

    }
}
