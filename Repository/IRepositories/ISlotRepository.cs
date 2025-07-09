using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
	public interface ISlotRepository
	{
		Task<List<Slot>> GetAllSlots();
		Task<List<Slot>> GetBusySlotsByConsultant(Guid consultantId, DateOnly appointmentDate);

		Task<Slot> GetSlotBySlotId(Guid slotId);
		Task<List<Slot>> GetSlotsByIdsAsync(List<Guid> slotIds);
		Task<List<Slot>?> GetBusySlotsByConsultantForUpdate(Guid appointmentId,Guid consultantId, DateOnly appointmentDate);
	}
}
