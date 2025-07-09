using BussinessObject;
using Microsoft.EntityFrameworkCore;
using Repository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
	public class SlotRepository : ISlotRepository
	{
		private readonly AppDbContext _appDbContext;
		public SlotRepository(AppDbContext appDbContext)
		{
			_appDbContext = appDbContext;
		}
		public async Task<List<Slot>> GetAllSlots()
		{
			return await _appDbContext.Slots.ToListAsync();
		}

		public async Task<List<Slot>> GetBusySlotsByConsultant(Guid consultantId, DateOnly appointmentDate)
		{
			var busySlots = await _appDbContext.AppointmentSlots
				.Where(x =>
					x.Appointment.ConsultantId == consultantId &&
					x.Appointment.AppointmentDate == appointmentDate)
				.Select(x => x.Slot)
				.Distinct()
				.ToListAsync();
			return busySlots;
		}

		public async Task<List<Slot>?> GetBusySlotsByConsultantForUpdate(Guid appointmentId,Guid consultantId, DateOnly appointmentDate)
		{
			var busySlots = await _appDbContext.AppointmentSlots
				.Where(x =>
					x.Appointment.AppointmentId != appointmentId &&
					x.Appointment.ConsultantId == consultantId &&
					x.Appointment.AppointmentDate == appointmentDate)
				.Select(x => x.Slot)
				.Distinct()
				.ToListAsync();
			return busySlots;
		}

		public async Task<Slot> GetSlotBySlotId(Guid slotId)
		{
			return await _appDbContext.Slots
				.FirstOrDefaultAsync(s => s.SlotId == slotId);
		}

		public async Task<List<Slot>> GetSlotsByIdsAsync(List<Guid> slotIds)
		{
			return await _appDbContext.Slots
			.Where(slot => slotIds.Contains(slot.SlotId))
			.ToListAsync();
		}
	}

}
