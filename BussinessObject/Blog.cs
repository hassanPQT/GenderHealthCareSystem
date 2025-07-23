using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessObject
{
    public class Blog
    {
        [Key]
        public Guid BlogId { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string Tittle { get; set; }

		[Column(TypeName = "nvarchar(max)")]
		public string Content { get; set; }
        public DateTime PublistDate { get; set; }

        public string? Image { get; set; }

        [MaxLength(10)]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
        public bool IsActive { get; set; }
    }
}
