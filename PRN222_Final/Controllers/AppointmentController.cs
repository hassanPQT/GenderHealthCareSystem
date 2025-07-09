using BussinessObject;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Helpers;
using PRN222_Final.Models;
using Repository.IRepositories;
using Service.IServices;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
	public class AppointmentController : Controller
	{
		private readonly IUserService _userService;
		private readonly ISlotService _slotService;
		private readonly IAppointmentService _appointmentService;
		private readonly IGoogleMeetService _googleService;

		public AppointmentController(IUserService userService, ISlotService slotService, IAppointmentService appointmentService, IGoogleMeetService googleMeetService)
		{
			_userService = userService;
			_slotService = slotService;
			_appointmentService = appointmentService;
			_googleService = googleMeetService;
		}

		public async Task<IActionResult> Index()
		{
			var consultants = await _userService.GetUsersByRoleAsync("CONSULTANT");
			ViewBag.Consultant = consultants;
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> GetSlots([FromBody] SlotRequestModel model)
		{
			var date = DateOnly.Parse(model.Date);
			var slots = await _slotService.GetFreeSlotForConsultant(Guid.Parse(model.ConsultantId), date);
			var formattedSlots = slots.Select(slot => new
			{
				id = slot.SlotId,
				startTime = slot.StartTime.ToString("HH:mm"),
				endTime = slot.EndTime.ToString("HH:mm")
			});

			return Json(formattedSlots);
		}
		[HttpPost("/appointment/slots/update")]
		public async Task<IActionResult> GetSlotsForUpdate([FromQuery] string id,[FromBody] SlotRequestModel model)
		{
			try
			{
				var date = DateOnly.Parse(model.Date);
				var slots = await _slotService.GetFreeSlotForConsultantForUpdate(Guid.Parse(id), Guid.Parse(model.ConsultantId), date);
				var formattedSlots = slots.Select(slot => new
				{
					id = slot.SlotId,
					startTime = slot.StartTime.ToString("HH:mm"),
					endTime = slot.EndTime.ToString("HH:mm")
				});

				return Json(formattedSlots);
			}
			catch (Exception ex)
			{

				return StatusCode(500, ex.Message); // Trả về lỗi chi tiết để debug
			}
		}

		[HttpPost]
		public async Task<IActionResult> Create( CreateAppointmentDTO request)
		{
			var consultant = await _userService.GetByIdAsync(Guid.Parse(request.ConsultantId));
			var accessToken = HttpContext.Session.GetString("GoogleAccessToken");
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);
			if (user == null)
			{
				return NotFound("User not found");
			}
			var slotIds = request.SlotIds.Select(Guid.Parse).ToList();
			var slotInfos = await _slotService.GetSlotsByIdsAsync(slotIds);
			var appointmentStartTime = slotInfos.Min(s => s.StartTime);
			var appointmentEndTime = slotInfos.Max(s => s.EndTime);
			var date = DateOnly.Parse(request.AppointmentDate);
			var startDateTime = date.ToDateTime(appointmentStartTime);
			var endDateTime = date.ToDateTime(appointmentEndTime);

			var meetLink = await _googleService.CreateGoogleMeetLinkAsync(
			accessToken,
			consultant.Email,
			startDateTime,
			endDateTime,
			"Cuộc hẹn với luật sư " + consultant.FullName
);

			var appointmentId = Guid.NewGuid();

			var appointment = new Appointment
			{
				AppointmentId = appointmentId,
				UserId = user.UserId,
				ConsultantId = Guid.Parse(request.ConsultantId),
				AppointmentDate = DateOnly.Parse(request.AppointmentDate),
				MeetingUrl = meetLink,
				AppointmentSlots = request.SlotIds.Select(slotId => new AppointmentSlots
				{
					SlotId = Guid.Parse(slotId),
					AppointmentId = appointmentId 
				}).ToList(),
				Note = request.Note,
				Status = Status.WAITING_PAYMENT.ToString(),
			};
			await _appointmentService.AddAsync(appointment);
			return RedirectToAction("GetAppointmentByUser");
		}

		[HttpGet]
		public async Task<IActionResult> Update(string id)
		{
			ViewBag.Appointment = await _appointmentService.GetById(Guid.Parse(id));
			var consultants = await _userService.GetUsersByRoleAsync("CONSULTANT");
			ViewBag.Consultant = consultants;
			return View("UpdateAppointment");
		}

		[HttpPost]
		public async Task<IActionResult> Update(UpdateAppointmentDTO request)
		{
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);
			if (user == null)
			{
				return NotFound("User not found");
			}
			var appointment = new Appointment
			{
				AppointmentId = Guid.Parse(request.AppointmentId),
				UserId = user.UserId,
				ConsultantId = Guid.Parse(request.ConsultantId),
				AppointmentDate = DateOnly.Parse(request.AppointmentDate),
				MeetingUrl = "string",
				AppointmentSlots = request.SlotIds.Select(slotId => new AppointmentSlots
				{
					SlotId = Guid.Parse(slotId),
					AppointmentId = Guid.Parse(request.AppointmentId)
				}).ToList(),
				Note = request.Note,
				Status = Status.WAITING_PAYMENT.ToString(),
			};
			await _appointmentService.Update(appointment);
			return RedirectToAction("GetAppointmentByUser");
		}


		public async Task<IActionResult> Cancel(string id)
		{
			await _appointmentService.Cancel(Guid.Parse(id));
			return RedirectToAction("GetAppointmentByUser");
		}

		[HttpGet("/appointment/user")]
		public async Task<IActionResult> GetAppointmentByUser(string? status)
		{
			if(status == null)
			{
				status = Status.WAITING_PAYMENT.ToString();
			}
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);
			if (user == null)
			{
				return NotFound("User not found");
			}
			var appointments = await _appointmentService.GetAppointmentsByUserAndStatus(user.UserId, status);
			ViewBag.Appointments = appointments;
			return View("UserAppointment");
		}

		[HttpGet("/appointment/consultant")]
		public async Task<IActionResult> GetAppointmentByConsultant(string? status)
		{
			if (status == null)
			{
				status = Status.WAITING_PAYMENT.ToString();
			}
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var consultant = await _userService.GetUserByEmail(email);
			if (consultant == null)
			{
				return NotFound("Consultant not found");
			}
			var appointments = await _appointmentService.GetAppointmentsByConsultantAndStatus(consultant.UserId, status);
			ViewBag.Appointments = appointments;
			return View("ConsultantAppointment");
		}

		public async Task<IActionResult> Complete(string id)
		{
			await _appointmentService.Complete(Guid.Parse(id));
			return RedirectToAction("GetAppointmentByConsultant");
		}
	}
}
