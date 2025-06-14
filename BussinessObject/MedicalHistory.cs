using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class MedicalHistory
    {
        [Key]
        public Guid MedicalHistoryId { get; set; }

        public Guid TestResultId { get; set; }

        public DateTime CreateAt { get; set; }

        public DateTime UpdateAt { get; set; }

        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }

        public string? Note { get; set; }


        [ForeignKey("TestResultId")]
        public TestResult TestResult { get; set; }


    }
}
