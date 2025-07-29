using BussinessObject;
using BussinessObject.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Helpers;
using PRN222_Final.Models;
using Repository.IRepositories;
using Service.IServices;
using Service.Services;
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
		private readonly IVnPayService _vnPayService;
		private readonly IPaymentService _paymentService;
		private readonly ILogger<AppointmentController> _logger;
		public AppointmentController(IUserService userService, ISlotService slotService, IAppointmentService appointmentService, IGoogleMeetService googleMeetService, IPaymentService paymentService, IVnPayService vnPayService, ILogger<AppointmentController> logger)
		{
			_userService = userService;
			_slotService = slotService;
			_appointmentService = appointmentService;
			_googleService = googleMeetService;
			_paymentService = paymentService;
			_vnPayService = vnPayService;
			_logger = logger;
		}

        /// <summary>
        /// Guest/Customer - Tư vấn (Xem danh sách tư vấn viên)
        /// </summary>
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

				return StatusCode(500, ex.Message); 
			}
		}

        /// <summary>
        /// Customer - Đặt lịch tư vấn trực tuyến
        /// </summary>
		[HttpPost]
        [Authorize(Roles = UserRoles.USER)]
		public async Task<IActionResult> Create(CreateAppointmentDTO request)
		{
			var consultant = await _userService.GetByIdAsync(Guid.Parse(request.ConsultantId));
			var accessToken = HttpContext.Session.GetString("GoogleAccessToken");
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var user = await _userService.GetUserByEmail(email);

			if (user == null)
			{
				return NotFound("User not found");
			}

			//_logger.LogInformation("Received SlotIds: {SlotIds}", string.Join(", ", request.SlotIds));
			//_logger.LogInformation("Received ConsultantId: {ConsultantId}", request.ConsultantId);
			//_logger.LogInformation("Received AppointmentDate: {AppointmentDate}", request.AppointmentDate);

			var slotIds = request.SlotIds
				.Where(id => Guid.TryParse(id, out _))
				.Select(Guid.Parse)
				.Distinct()
				.ToList();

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
				"Cuộc hẹn với bác sĩ " + consultant.FullName
			);

			var slotCount = slotInfos.Count;
			var pricePerHour = consultant.PricePerHour ?? 0;
			var totalPrice = Math.Round(slotCount * pricePerHour, 0);


			foreach (var slot in slotInfos)
			{
				var slotDuration = (slot.EndTime - slot.StartTime).TotalHours;
				_logger.LogInformation("Slot {Start} - {End}: {Duration} hours", slot.StartTime, slot.EndTime, slotDuration);
			}
			
			_logger.LogInformation("Total price: {Price}", totalPrice);

			var appointmentId = Guid.NewGuid();

			var appointment = new Appointment
			{
				AppointmentId = appointmentId,
				UserId = user.UserId,
				ConsultantId = Guid.Parse(request.ConsultantId),
				AppointmentDate = date,
				MeetingUrl = meetLink,
				AppointmentSlots = slotIds.Select(slotId => new AppointmentSlots
				{
					SlotId = slotId,
					AppointmentId = appointmentId
				}).ToList(),
				Note = request.Note,
				Status = Status.WAITING_PAYMENT.ToString(),
			};

			await _appointmentService.AddAsync(appointment);

			var payment = new Payment
			{
				PaymentId = Guid.NewGuid(),
				PaymentDate = DateOnly.FromDateTime(DateTime.Now),
				PaymentMethod = "VNPay",
				PaymentPrice = (double)totalPrice,
				AppointmentId = appointmentId,
				Status = Statuss.PENDING.ToString()
			};
			await _paymentService.CreatePaymentAsync(payment);

			var paymentModel = new PaymentInformationModel
			{
				Amount = (double)totalPrice,
				OrderType = "billpayment",
				OrderDescription = $"Thanh toán lịch hẹn tư vấn {appointmentId}",
				Name = user.FullName ?? "Khách hàng",
				OrderId = appointmentId.ToString()
			};

			var paymentUrl = _vnPayService.CreatePaymentUrl(paymentModel, HttpContext, "APPOINTMENT");
			return Redirect(paymentUrl);
		}

        /// <summary>
        /// Customer - Xử lý callback thanh toán VNPay cho appointment
        /// </summary>
		[HttpGet]    
		public async Task<IActionResult> PaymentCallbackVnpayAsync()
		{
			var response = _vnPayService.HandlePaymentCallback(Request.Query);

			if (!response.Success)
			{
				TempData["ErrorMessage"] = "Thanh toán thất bại!";
				return RedirectToAction("GetAppointmentByUser", "Appointment");
			}

			if (!Guid.TryParse(response.OrderId, out var appointmentId))
			{
				TempData["ErrorMessage"] = "Mã giao dịch không hợp lệ.";
				return RedirectToAction("GetAppointmentByUser", "Appointment");
			}

			var payment = await _paymentService.GetPaymentByAppointmentIdAsync(appointmentId);
			if (payment == null)
			{
				TempData["ErrorMessage"] = "Không tìm thấy giao dịch thanh toán.";
				return RedirectToAction("GetAppointmentByUser", "Appointment");
			}
			// Cập nhật trạng thái thanh toán
			payment.Status = Statuss.COMPLETE.ToString();
			await _paymentService.UpdatePaymentAsync(payment);
			var appointment = await _appointmentService.GetById(appointmentId);
			if (appointment == null)
			{
				TempData["ErrorMessage"] = "Không tìm thấy cuộc hẹn.";
				return RedirectToAction("GetAppointmentByUser", "Appointment");
			}
			// Cập nhật trạng thái cuộc hẹn
			appointment.Status = Status.WAITING_MEETING.ToString();
			await _appointmentService.UpdateStatus(appointment, Status.WAITING_MEETING.ToString());
			TempData["SuccessMessage"] = "Thanh toán thành công cho cuộc hẹn!";
			return Redirect("/appointment/user?status=WAITING_MEETING");
		}

        /// <summary>
        /// Customer - Cập nhật lịch tư vấn
        /// </summary>
		[HttpGet]
        [Authorize(Roles = UserRoles.USER)]
		public async Task<IActionResult> Update(string id)
		{
			ViewBag.Appointment = await _appointmentService.GetById(Guid.Parse(id));
			var consultants = await _userService.GetUsersByRoleAsync("CONSULTANT");
			ViewBag.Consultant = consultants;
			return View("UpdateAppointment");
		}

		[HttpPost]
        [Authorize(Roles = UserRoles.USER)]
		public async Task<IActionResult> Update(UpdateAppointmentDTO request)
		{
			var consultant = await _userService.GetByIdAsync(Guid.Parse(request.ConsultantId));
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var accessToken = HttpContext.Session.GetString("GoogleAccessToken");
			var user = await _userService.GetUserByEmail(email);
			if (user == null)
			{
				return NotFound("User not found");
			}
			var slotIds = request.SlotIds
				.Where(id => Guid.TryParse(id, out _))
				.Select(Guid.Parse)
				.Distinct()
				.ToList();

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
				"Cuộc hẹn với bác sĩ " + consultant.FullName
			);

			var appointment = new Appointment
			{
				AppointmentId = Guid.Parse(request.AppointmentId),
				UserId = user.UserId,
				ConsultantId = Guid.Parse(request.ConsultantId),
				AppointmentDate = DateOnly.Parse(request.AppointmentDate),
				MeetingUrl = meetLink,
				AppointmentSlots = request.SlotIds.Select(slotId => new AppointmentSlots
				{
					SlotId = Guid.Parse(slotId),
					AppointmentId = Guid.Parse(request.AppointmentId)
				}).ToList(),
				Note = request.Note,
				Status = Status.WAITING_MEETING.ToString(),
			};
			await _appointmentService.Update(appointment);
			return Redirect("/appointment/user?status=WAITING_MEETING");
		}

  //      /// <summary>
  //      /// Customer - Hủy lịch tư vấn
  //      /// </summary>
  //      [Authorize(Roles = UserRoles.USER)]
		//public async Task<IActionResult> Cancel(string id)
		//{
		//	await _appointmentService.Cancel(Guid.Parse(id));
		//	return RedirectToAction("GetAppointmentByUser");
		//}

        /// <summary>
        /// Customer - Xem lịch tư vấn của mình
        /// </summary>
		[HttpGet("/appointment/user")]
        [Authorize(Roles = UserRoles.USER)]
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

        /// <summary>
        /// Consultant - Xem lịch tư vấn (khách hàng đã đặt)
        /// </summary>
		[HttpGet("/appointment/consultant")]
        [Authorize(Roles = UserRoles.CONSULTANT)]
		public async Task<IActionResult> GetAppointmentByConsultant(string? status)
		{
			if (status == null)
			{
				status = Status.WAITING_MEETING.ToString();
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

        /// <summary>
        /// Consultant - Hoàn thành cuộc tư vấn
        /// </summary>
        [Authorize(Roles = UserRoles.CONSULTANT)]
		public async Task<IActionResult> Complete(string id)
		{
			await _appointmentService.Complete(Guid.Parse(id));
			return RedirectToAction("GetAppointmentByConsultant");
		}
	}
}
