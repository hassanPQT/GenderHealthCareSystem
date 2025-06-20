using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class Question
    {
		public enum Statuss
        {
            OPEN, ANSWERED, CANCEL
		}

		[Key]
        public Guid QuestionId { get; set; }

        [MaxLength(50)]
        public string Tittle { get; set; }


        public string Content { get; set; }


        public string? Answer { get; set; }

        public DateTime? AnswerDate { get; set; }
        public DateTime PublishDate { get; set; }

        public Guid UserId { get; set; }

        public Guid? ConsultantId { get; set; }

        //[ForeignKey("UserId")]
        public User User { get; set; }

        //[ForeignKey("ConsultantId")]
        public User Consultant { get; set; }
        public string Status { get; set; }
	}
}
