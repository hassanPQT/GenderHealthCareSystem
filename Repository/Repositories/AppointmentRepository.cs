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
	public class AppointmentRepository : IAppointmentRepository
	{
		private readonly AppDbContext _context;

		public AppointmentRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task AddAsync(Appointment appointment)
		{
			await _context.Appointments.AddAsync(appointment);
			await _context.SaveChangesAsync();
		}

		public async Task Cancel(Guid id)
		{
			var appointment = await _context.Appointments.FindAsync(id);
			if (appointment != null)
			{
				appointment.Status = Status.CANCEL.ToString();
				await _context.SaveChangesAsync();
			}
			
		}

		public async Task Complete(Guid id)
		{
			var appointment = await _context.Appointments.FindAsync(id);
			appointment.Status = Status.COMPLETE.ToString();
			await _context.SaveChangesAsync();
		}

		public async Task<List<Appointment>> GetAppointmentsByConsultantAndStatus(Guid consultantId, string status)
		{
			return await _context.Appointments
				.Include(a => a.Consultant)
				.Include(a => a.User)
				.Include(a => a.AppointmentSlots).ThenInclude(a => a.Slot)
				.Where(a => a.ConsultantId == consultantId && a.Status == status)
				.ToListAsync();
		}

		public async Task<List<Appointment>> GetAppointmentsByUserAndStatus(Guid userId, string status)
		{
			return await _context.Appointments.Include(a => a.Consultant).Include(a => a.User).Include(a => a.AppointmentSlots).ThenInclude(a => a.Slot)
				.Where(a => a.UserId == userId && a.Status == status)
				.ToListAsync();
		}

		public async Task<Appointment> GetById(Guid id)
		{
			return await _context.Appointments
				.Include(a => a.Consultant)
				.Include(a => a.User)
				.Include(a => a.AppointmentSlots).ThenInclude(a => a.Slot)
				.FirstOrDefaultAsync(a => a.AppointmentId == id);
		}

		public async Task Update(Appointment appointment)
		{
			var existingAppointment = _context.Appointments
				.Include(a => a.AppointmentSlots) 
				.FirstOrDefault(a => a.AppointmentId == appointment.AppointmentId);

			if (existingAppointment != null)
			{
				// Update các field cơ bản
				existingAppointment.ConsultantId = appointment.ConsultantId;
				existingAppointment.AppointmentDate = appointment.AppointmentDate;
				existingAppointment.Note = appointment.Note;
				existingAppointment.Status = appointment.Status;
				existingAppointment.MeetingUrl = appointment.MeetingUrl;

				// 1. Xoá các slots cũ
				existingAppointment.AppointmentSlots.Clear();

				// 2. Thêm lại các slots mới (giả sử appointment.AppointmentSlots chứa các slot mới)
				foreach (var newSlot in appointment.AppointmentSlots)
				{
					existingAppointment.AppointmentSlots.Add(new AppointmentSlots
					{
						AppointmentId = appointment.AppointmentId,
						SlotId = newSlot.SlotId
					});
				}

				await _context.SaveChangesAsync();
			}
		}

		public async Task UpdateStatus(Appointment  appointment, string status)
		{
			appointment.Status = status;
			_context.Appointments.Update(appointment);
			await _context.SaveChangesAsync();
		}
	}
}
