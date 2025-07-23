using BussinessObject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Models;
using Service.IServices;
using Service.Services;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
    [Authorize(Roles = UserRoles.STAFF)]
    public class StaffBookingController : Controller
    {
        private readonly IStaffBookingService _bookingService;
        private readonly IUserService _userService;
        private readonly IResultService _resultService;
        private readonly IServiceServices _serviceService;
        private readonly IFeedbackService _feedbackService;

        public StaffBookingController(IStaffBookingService bookingService, IUserService userService, IResultService resultService, IServiceServices serviceService, IFeedbackService feedbackService)
        {
            _bookingService = bookingService;
            _userService = userService;
            _resultService = resultService;
            _serviceService = serviceService;
            _feedbackService = feedbackService;
        }

        /// <summary>
        /// Staff - Xem lịch sử đặt xét nghiệm
        /// </summary>
        // GET: TestBooking
        //[Authorize (Roles = "Staff")]
        public async Task<IActionResult> Index()
        {
            var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(staffId) || !Guid.TryParse(staffId, out Guid parsedStaffId))
            {
                ModelState.AddModelError(string.Empty, "Unable to identify staff member. Please login again.");
                return View(new List<TestBooking>());
            }

            var bookings = await _bookingService.GetBookingsByStaffIdAsync(parsedStaffId);

            // Tạo từ điển chứa thông tin đã feedback hay chưa
            var feedbackStatusMap = new Dictionary<Guid, bool>();
            foreach (var booking in bookings)
            {
                bool hasFeedback = await _bookingService.HasCommentBookingAsync(booking.TestBookingId);
                feedbackStatusMap[booking.TestBookingId] = hasFeedback;
            }

            ViewBag.FeedbackMap = feedbackStatusMap;

            return View(bookings);
        }

        /// <summary>
        /// Staff - Xem hồ sơ bệnh nhân và chi tiết đặt xét nghiệm
        /// </summary>
        // GET: TestBooking/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var staffIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(staffIdClaim) || !Guid.TryParse(staffIdClaim, out Guid staffId))
                {
                    TempData["ErrorMessage"] = "You must be logged in as staff to view booking details.";
                    return RedirectToAction("Login", "Account");
                }

                var testBooking = await _bookingService.GetTestBookingWithDetailsAsync(id);
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Test booking not found.";
                    return RedirectToAction(nameof(Index));
                }

                if (testBooking.StaffId != staffId)
                {
                    TempData["ErrorMessage"] = "You are not authorized to view this test booking.";
                    return RedirectToAction(nameof(Index));
                }

                // Sử dụng StaffBookingDetailModel
                var viewModel = new StaffBookingDetailModel
                {
                    TestBooking = testBooking
                };

                // Map với StaffTestResultDetailModel
                if (testBooking.TestResults != null && testBooking.TestResults.Any())
                {
                    viewModel.TestResults = testBooking.TestResults.Select(tr => new StaffTestResultDetailModel
                    {
                        TestResultId = tr.TestResultId,
                        TestName = tr.TestName ?? "Unknown Test",
                        ServiceName = tr.Service?.ServiceName ?? "Unknown Service",
                        ServicePrice = tr.Service?.Price ?? 0,
                        Status = tr.Status,
                        TestDate = tr.TestDate,
                        SampleReceivedDate = tr.SampleReceivedDate,
                        ResultDate = tr.ResultDate,
                        ResultDetail = tr.ResultDetail
                    }).ToList();

                    // Calculate costs
                    viewModel.TotalServiceCost = (decimal)viewModel.TestResults.Sum(tr => tr.ServicePrice);
                }

                viewModel.TotalAmount = viewModel.TotalServiceCost + viewModel.BookingFees + viewModel.Tax - viewModel.Discount;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test booking: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Staff - Tạo đặt lịch xét nghiệm cho bệnh nhân
        /// </summary>
        // GET: TestBooking/Create
        public async Task<IActionResult> Create()
        {
            var services = await _serviceService.GetServicesAsync();
            var viewModel = new StaffBookingModels
            {
                AvailableServices = services
            };
            return View(viewModel);
        }

        // POST: TestBooking/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StaffBookingModels booking)
        {

            ModelState.Remove(nameof(StaffBookingModels.Note));
            ModelState.Remove(nameof(StaffBookingModels.PhoneNumber));

            try
            {
                var services = await _serviceService.GetServicesAsync();
                ViewData["Services"] = services;
                booking.AvailableServices = services.ToList();

                if (!ModelState.IsValid)
                {
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                    }
                    return View(booking);
                }

                if (!booking.SelectedServices.Any())
                {
                    ModelState.AddModelError("SelectedServices", "Please select at least one service");
                    return View(booking);
                }

                if (!booking.AppointmentDate.HasValue)
                {
                    ModelState.AddModelError("AppointmentDate", "Please select an appointment date");
                    return View(booking);
                }

                if (booking.AppointmentDate.Value.Date < DateTime.Now.Date)
                {
                    ModelState.AddModelError("AppointmentDate", "Appointment date cannot be in the past");
                    return View(booking);
                }

                var user = await _userService.GetUserByPhoneAsync(booking.PhoneNumber);

                var staffIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(staffIdClaim) || !Guid.TryParse(staffIdClaim, out Guid staffId))
                {
                    ModelState.AddModelError(string.Empty, "Unable to identify staff member. Please login again.");
                    return View(booking);
                }

                var selectedServices = await _serviceService.GetServicesByIdsAsync(booking.SelectedServices);
                if (!selectedServices.Any())
                {
                    ModelState.AddModelError("SelectedServices", "Selected services not found");
                    return View(booking);
                }

                var appointmentDateTime = booking.AppointmentDate.Value;
                if (!string.IsNullOrEmpty(booking.SelectedTimeSlot))
                {
                    if (TimeSpan.TryParse(booking.SelectedTimeSlot, out TimeSpan timeSlot))
                    {
                        appointmentDateTime = booking.AppointmentDate.Value.Date.Add(timeSlot);
                    }
                }

                var testBooking = new TestBooking
                {
                    TestBookingId = Guid.NewGuid(),
                    UserId = user?.UserId,
                    User = user,
                    StaffId = staffId,
                    Staff = await _userService.GetByIdAsync(staffId),
                    Status = "PENDING",
                    BookingDate = appointmentDateTime,
                    TotalPrice = 0,
                    Note = booking.Note ?? string.Empty,
                    TestResults = new List<TestResult>()
                };

                // Add test results for each selected service
                double totalPrice = 0;
                foreach (var service in selectedServices)
                {
                    var testResult = new TestResult
                    {
                        TestResultId = Guid.NewGuid(),
                        TestBookingId = testBooking.TestBookingId,
                        TestBooking = testBooking,
                        ServiceId = service.ServiceId,
                        Service = service,
                        TestName = service.ServiceName,
                        ResultDetail = null,
                        TestDate = appointmentDateTime,
                        SampleReceivedDate = null,
                        ResultDate = null,
                        Status = false
                    };

                    testBooking.TestResults.Add(testResult);
                    totalPrice += service.Price;
                }

                testBooking.TotalPrice = totalPrice;

                await _bookingService.AddBookingAsync(testBooking);

                TempData["SuccessMessage"] = $"Booking created successfully! Booking ID: TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error creating booking: {ex.Message}");

                // Add error message for user
                ModelState.AddModelError(string.Empty, "An error occurred while creating the booking. Please try again.");
                try
                {
                    var services = await _serviceService.GetServicesAsync();
                    ViewData["Services"] = services;
                    booking.AvailableServices = services.ToList();
                }
                catch
                {
                }

                return View(booking);
            }
        }

        /// <summary>
        /// Staff - Chỉnh sửa thông tin đặt xét nghiệm
        /// </summary>
        // GET: TestBooking/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var services = await _serviceService.GetServicesAsync();
            var selectedServiceIds = booking.TestResults.Select(tr => tr.ServiceId).ToList();

            var model = new StaffBookingModels
            {
                PhoneNumber = booking.User?.PhoneNumber ?? string.Empty,
                Note = booking.Note,
                AppointmentDate = booking.BookingDate,
                SelectedTimeSlot = booking.BookingDate.ToString("HH:mm") ?? string.Empty,
                SelectedServices = selectedServiceIds,
                AvailableServices = services
            };

            ViewData["BookingId"] = booking.TestBookingId;

            return View(model);
        }

        // POST: TestBooking/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, StaffBookingModels booking)
        {

            ModelState.Remove(nameof(StaffBookingModels.Note));
            ModelState.Remove(nameof(StaffBookingModels.PhoneNumber));

            var allServices = await _serviceService.GetServicesAsync();
            booking.AvailableServices = allServices;

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
                return View(booking);
            }

            var existingBooking = await _bookingService.GetBookingByIdAsync(id);
            if (existingBooking == null)
            {
                return NotFound();
            }

            var user = await _userService.GetUserByPhoneAsync(booking.PhoneNumber);

            var staffId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            await _resultService.DeleteByBookingIdAsync(id);
            await _feedbackService.DeleteFeedbacksByTestBookingIdAsync(id);

            existingBooking.UserId = user?.UserId;
            existingBooking.StaffId = staffId;
            existingBooking.Note = booking.Note;
            existingBooking.BookingDate = booking.AppointmentDate ?? DateTime.Now;
            existingBooking.BookingDate = DateTime.Now;
            existingBooking.Status = "PENDING";

            var selectedServices = await _serviceService.GetServicesByIdsAsync(booking.SelectedServices);
            existingBooking.TotalPrice = selectedServices.Sum(s => s.Price);

            await _bookingService.UpdateBookingAsync(existingBooking);

            // Add new test results
            var testResults = selectedServices.Select(service => new TestResult
            {
                TestResultId = Guid.NewGuid(),
                TestBookingId = existingBooking.TestBookingId,
                ServiceId = service.ServiceId,
                TestName = service.ServiceName,
                TestDate = DateTime.Now,
                Status = false
            }).ToList();

            await _resultService.AddTestResultAsync(testResults);

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Staff - Xóa đặt xét nghiệm
        /// </summary>
        // GET: TestBooking/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testBooking = await _bookingService.GetBookingByIdAsync((Guid)id);
            if (testBooking == null)
            {
                return NotFound();
            }

            return View(testBooking);
        }

        // POST: TestBooking/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var testBooking = await _bookingService.GetBookingByIdAsync((Guid)id);
            if (testBooking != null)
            {
                await _resultService.DeleteByBookingIdAsync(testBooking.TestBookingId);
                await _feedbackService.DeleteFeedbacksByTestBookingIdAsync(testBooking.TestBookingId);
                await _bookingService.DeleteBookingAsync(testBooking.TestBookingId);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> TestBookingExists(Guid id)
        {
            return await _bookingService.GetBookingByIdAsync(id) != null;
        }
    }
}
