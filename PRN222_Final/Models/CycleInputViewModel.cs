namespace PRN222_Final.Models
{
	public class CycleInputViewModel
	{
		public string CycleType { get; set; } = "regular";
		public CreateMenstrualCyclesModel RegularCycle { get; set; }
		public CreateIrregularCycleModel IrregularCycle { get; set; }
	}
}
