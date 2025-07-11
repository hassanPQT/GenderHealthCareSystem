using BussinessObject;
using Repository.IRepositories;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
	public class SlotService : ISlotService
	{
		private readonly ISlotRepository _slotRepository;

		public SlotService(ISlotRepository slotRepository)
		{
			_slotRepository = slotRepository;
		}

		public async Task<List<Slot>> GetAllSlots()
		{
			return await _slotRepository.GetAllSlots();
		}

		public async Task<List<Slot>> GetBusySlotsByConsultant(Guid consultantId, DateOnly appointmentDate)
		{
			return await _slotRepository.GetBusySlotsByConsultant(consultantId, appointmentDate);
		}

		public async Task<List<Slot>?> GetBusySlotsByConsultantForUpdate(Guid appointmentId, Guid consultantId, DateOnly appointmentDate)
		{
			return await _slotRepository.GetBusySlotsByConsultantForUpdate(appointmentId, consultantId, appointmentDate);
		}

		public async Task<List<Slot>> GetFreeSlotForConsultant(Guid consultantId, DateOnly appointmentDate)
		{
			var allSlots = await GetAllSlots();
			
			var busySlots = await GetBusySlotsByConsultant(consultantId, appointmentDate);
			var freeSlots = allSlots
				.Where(slot => !busySlots.Any(busySlot => busySlot.SlotId == slot.SlotId))
				.ToList();
			var currentDate = DateOnly.FromDateTime(DateTime.Now);

			if (appointmentDate == currentDate)
			{
				var now = TimeOnly.FromDateTime(DateTime.Now);
				freeSlots = freeSlots
					.Where(slot => slot.StartTime > now)
					.ToList();
			}
			return freeSlots.OrderBy(s => s.StartTime).ToList();
		}

		public async Task<List<Slot>> GetFreeSlotForConsultantForUpdate(Guid appointmentId,Guid consultantId, DateOnly appointmentDate)
		{
			var allSlots = await GetAllSlots();

			var busySlots = await GetBusySlotsByConsultantForUpdate(appointmentId, consultantId, appointmentDate);
			var freeSlots = allSlots;
			if (busySlots != null)
			{
				freeSlots = allSlots
			   .Where(slot => !busySlots.Any(busySlot => busySlot.SlotId == slot.SlotId))
			   .ToList();
			}

			var currentDate = DateOnly.FromDateTime(DateTime.Now);

			if (appointmentDate == currentDate)
			{
				var now = TimeOnly.FromDateTime(DateTime.Now);
				freeSlots = freeSlots
					.Where(slot => slot.StartTime > now)
					.ToList();
			}
			return freeSlots.OrderBy(s => s.StartTime).ToList();
		}

		public async Task<Slot> GetSlotBySlotId(Guid slotId)
		{
			return await _slotRepository.GetSlotBySlotId(slotId);
		}

		public async Task<List<Slot>> GetSlotsByIdsAsync(List<Guid> slotIds)
		{
			return await _slotRepository.GetSlotsByIdsAsync(slotIds);
		}
	}
}
