using BussinessObject;
using BussinessObject.Enums;
using Repository.IRepositories;
using Service.Extensions;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
	public class MenstrualCycleService : IMenstrualCycleService
	{
		private readonly IMenstrualCycleRespository _menstrualCycleRepository;

		public MenstrualCycleService(IMenstrualCycleRespository menstrualCycleRepository)
		{
			_menstrualCycleRepository = menstrualCycleRepository;
		}

		public async Task AddAsync(MenstrualCycle menstrualCycle)
		{
			await _menstrualCycleRepository.AddAsync(menstrualCycle);
		}

		public void CalculateCycleInfo(MenstrualCycle cycle)
		{
			var cycleLength = cycle.CycleLength ?? 28;

			//  EndDate nếu chưa có
			if (cycle.EndDate == default(DateOnly))
			{
				cycle.EndDate = cycle.StartDate.AddDays(cycleLength - 1);
			}

			// OvulationDate nếu chưa có
			if (cycle.OvulationDate == null)
			{
				cycle.OvulationDate = cycle.StartDate.AddDays(cycleLength - 14);
			}

			// Chỉ tính FertilityWindow nếu chưa có
			if (cycle.FertilityWindowStart == null || cycle.FertilityWindowEnd == null)
			{
				cycle.FertilityWindowStart = cycle.OvulationDate?.AddDays(-6);
				cycle.FertilityWindowEnd = cycle.OvulationDate?.AddDays(5);
			}

			// Chỉ tính PillReminder nếu chưa có
			if (cycle.PillReminder == null)
			{
				cycle.PillReminder = cycle.StartDate.AddDays(-1);
			}
		}
		public List<(DateOnly Date, CycleDayType DayType)> GetExtendedCycleDayTypes(MenstrualCycle latestCycle, DateTime startRange, DateTime endRange)
		{

			var result = new List<(DateOnly, CycleDayType)>();

			var currentDate = DateOnly.FromDateTime(startRange);
			var endDate = DateOnly.FromDateTime(endRange);

			while (currentDate <= endDate)
			{
				var dayType = GetDayTypeForDate(currentDate, latestCycle);
				result.Add((currentDate, dayType));
				currentDate = currentDate.AddDays(1);
			}

			return result;
		}
		private CycleDayType GetDayTypeForDate(DateOnly date, MenstrualCycle cycle)
		{
			// Sử dụng dữ liệu thực từ database
			var periodLength = cycle.PeriodLength ?? 5;
			var ovulationDate = cycle.OvulationDate ?? cycle.StartDate.AddDays((cycle.CycleLength ?? 28) - 14);
			var fertileStart = cycle.FertilityWindowStart ?? ovulationDate.AddDays(-6);
			var fertileEnd = cycle.FertilityWindowEnd ?? ovulationDate.AddDays(5);

			// Kiểm tra ngày hiện tại thuộc chu kì nào
			if (IsDateInCurrentCycle(date, cycle))
			{
				// 1. Menstruation (trong khoảng StartDate đến StartDate + PeriodLength)
				if (date >= cycle.StartDate && date < cycle.StartDate.AddDays(periodLength))
					return CycleDayType.Menstruation;

				// 2. Fertile window
				if (date >= fertileStart && date <= fertileEnd)
				{
					var daysSinceOvulation = (date.ToDateTime(TimeOnly.MinValue) - ovulationDate.ToDateTime(TimeOnly.MinValue)).Days;

					if (date == ovulationDate)
						return CycleDayType.Ovulation;
					else if (daysSinceOvulation >= -2 && daysSinceOvulation < 0)
						return CycleDayType.HighFertility;
					else if (daysSinceOvulation < -2)
						return CycleDayType.Fertile;
					else // daysSinceOvulation > 0
						return CycleDayType.RelativeSafe;
				}

				// 3. Absolute Safe (các ngày còn lại trong chu kì)
				return CycleDayType.AbsoluteSafe;
			}
			else
			{
				// Tính toán cho các chu kì khác dựa trên chu kì gốc
				return GetDayTypeForExtendedCycle(date, cycle);
			}
		}
		private CycleDayType GetDayTypeForExtendedCycle(DateOnly date, MenstrualCycle referenceCycle)
		{
			var cycleLength = referenceCycle.CycleLength ?? 28;
			var periodLength = referenceCycle.PeriodLength ?? 5;

			// Tính chu kì nào chứa ngày này
			var daysDiff = (date.ToDateTime(TimeOnly.MinValue) - referenceCycle.StartDate.ToDateTime(TimeOnly.MinValue)).Days;
			var cycleNumber = (int)Math.Floor((double)daysDiff / cycleLength);

			// Tính StartDate của chu kì chứa ngày này
			var cycleStartDate = referenceCycle.StartDate.AddDays(cycleNumber * cycleLength);
			var dayInCycle = (date.ToDateTime(TimeOnly.MinValue) - cycleStartDate.ToDateTime(TimeOnly.MinValue)).Days;

			// Tính các ngày quan trọng trong chu kì này
			var ovulationDay = cycleLength - 14;
			var fertileStartDay = ovulationDay - 6;
			var fertileEndDay = ovulationDay + 5;
			var highFertilityStartDay = ovulationDay - 2;

			// Xác định loại ngày
			if (dayInCycle < periodLength)
				return CycleDayType.Menstruation;
			else if (dayInCycle == ovulationDay)
				return CycleDayType.Ovulation;
			else if (dayInCycle >= highFertilityStartDay && dayInCycle < ovulationDay)
				return CycleDayType.HighFertility;
			else if (dayInCycle >= fertileStartDay && dayInCycle < highFertilityStartDay)
				return CycleDayType.Fertile;
			else if (dayInCycle > ovulationDay && dayInCycle <= fertileEndDay)
				return CycleDayType.RelativeSafe;
			else
				return CycleDayType.AbsoluteSafe;
		}
		private bool IsDateInCurrentCycle(DateOnly date, MenstrualCycle cycle)
		{
			return date >= cycle.StartDate && date <= cycle.EndDate;
		}
		//private MenstrualCycle FindCycleForDate(DateOnly date, MenstrualCycle referenceCycle, int cycleLength, int periodLength)
		//{
		//	// Tính toán chu kỳ giả định cho ngày cụ thể
		//	var daysSinceReference = (date.ToDateTime(TimeOnly.MinValue) - referenceCycle.StartDate.ToDateTime(TimeOnly.MinValue)).Days;
		//	var cycleOffset = (int)Math.Floor((double)daysSinceReference / cycleLength);

		//	var cycleStart = referenceCycle.StartDate.AddDays(cycleOffset * cycleLength);
		//	var cycleEnd = cycleStart.AddDays(cycleLength - 1);
		//	var ovulationDate = cycleStart.AddDays(cycleLength - 14);

		//	return new MenstrualCycle
		//	{
		//		StartDate = cycleStart,
		//		EndDate = cycleEnd,
		//		OvulationDate = ovulationDate,
		//		CycleLength = cycleLength,
		//		PeriodLength = periodLength,
		//		FertilityWindowStart = ovulationDate.AddDays(-6),
		//		FertilityWindowEnd = ovulationDate.AddDays(5)
		//	};
		//}
		public async Task<List<MenstrualCycle>> GetByUserIdAsync(Guid userId)
		{
			return await _menstrualCycleRepository.GetByUserIdAsync(userId);
		}

		public async Task<MenstrualCycle?> GetLatestCycleAsync(Guid userId)
		{
			return await _menstrualCycleRepository.GetLatestCycleAsync(userId);
		}
	}
}
