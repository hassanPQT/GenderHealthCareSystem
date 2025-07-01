using System.ComponentModel.DataAnnotations;

namespace PRN222_Final.Models
{
	public class CreateIrregularCycleModel
	{
		[Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu chu kỳ gần nhất.")]
		public DateTime StartDate { get; set; }

		[Required(ErrorMessage = "Vui lòng chọn độ dài chu kỳ ngắn nhất.")]
		public int ShortestCycleLength { get; set; }

		[Required(ErrorMessage = "Vui lòng chọn độ dài chu kỳ dài nhất.")]
		public int LongestCycleLength { get; set; }

		[Required(ErrorMessage = "Vui lòng chọn số ngày hành kinh.")]
		public int PeriodLength { get; set; }
	}
}
