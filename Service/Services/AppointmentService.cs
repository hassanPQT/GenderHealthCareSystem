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
	public class AppointmentService : IAppointmentService
	{
		private readonly IAppointmentRepository _repo;

		public AppointmentService(IAppointmentRepository repo)
		{
			_repo = repo;
		}

		public async Task AddAsync(Appointment appointment)
		{
			await _repo.AddAsync(appointment);
		}

		public async Task Cancel(Guid id)
		{
			await _repo.Cancel(id);
		}

		public async Task Complete(Guid id)
		{
			await _repo.Complete(id); 
		}

		public async Task<List<Appointment>> GetAppointmentsByConsultantAndStatus(Guid consultantId, string status)
		{
			return await _repo.GetAppointmentsByConsultantAndStatus(consultantId, status);
		}

		public async Task<List<Appointment>> GetAppointmentsByUserAndStatus(Guid userId, string status)
		{
			return await _repo.GetAppointmentsByUserAndStatus(userId, status);
		}

		public async Task<Appointment> GetById(Guid id)
		{
			return await _repo.GetById(id);
		}

		public async Task Update(Appointment appointment)
		{
			await _repo.Update(appointment);
		}

		public async Task UpdateStatus(Appointment appointment, string status)
		{
			await _repo.UpdateStatus(appointment, status);
		}
	}
}
