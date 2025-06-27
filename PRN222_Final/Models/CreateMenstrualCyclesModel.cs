using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{
	public class CreateMenstrualCyclesModel
	{
		public Guid MenstrualCycleId { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public int? PeriodLength { get; set; }

		[MaxLength(100)]
		public string? Note { get; set; }
	}
}
