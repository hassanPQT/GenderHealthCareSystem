using BussinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.IRepositories
{
	public interface IAppointmentRepository
	{
		Task AddAsync(Appointment appointment);

		Task Complete(Guid id);
		Task Update(Appointment appointment);
		Task Cancel(Guid id);

		Task<Appointment> GetById(Guid id);
		Task<List<Appointment>> GetAppointmentsByUserAndStatus(Guid userId, string status);

		Task<List<Appointment>> GetAppointmentsByConsultantAndStatus(Guid consultantId, string status);
		Task UpdateStatus(Appointment appointment, string status);

	}
}
