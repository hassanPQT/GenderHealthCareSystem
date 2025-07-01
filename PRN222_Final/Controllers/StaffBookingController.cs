using BussinessObject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRN222_Final.Models;
using Service.IServices;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
    public class StaffBookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IUserService _userService;
        private readonly IResultService _resultService;
        private readonly IServiceServices _serviceService;
        private readonly IFeedbackService _feedbackService;

        public StaffBookingController(IBookingService bookingService, IUserService userService, IResultService resultService, IServiceServices serviceService, IFeedbackService feedbackService)
        {
            _bookingService = bookingService;
            _userService = userService;
            _resultService = resultService;
            _serviceService = serviceService;
            _feedbackService = feedbackService;
        }

        // GET: TestBooking
        //[Authorize (Roles = "Staff")]
        public async Task<IActionResult> Index()
        {
            return View(await _bookingService.GetBookingsAsync());
        }

        // GET: TestBooking/Details/5
        public async Task<IActionResult> Details(Guid? id)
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

        // GET: TestBooking/Create
        public async Task<IActionResult> Create()
        {
            var services = await _serviceService.GetServicesAsync();
            ViewData["Services"] = services;
            return View(new BookingModels());
        }

        // POST: TestBooking/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingModels booking)
        {

            var services = await _serviceService.GetServicesAsync();
            ViewData["Services"] = services;

            var user = await _userService.GetUserByPhoneAsync(booking.PhoneNumber);
            if (user == null)
            {
                ModelState.AddModelError("phoneNumber", "Phone number does not exist.");
                return View(booking);
            }

            var staffId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var testBooking = new TestBooking
            {
                TestBookingId = Guid.NewGuid(),
                UserId = user.UserId,
                User = user,
                StaffId = staffId,
                Staff = await _userService.GetByIdAsync(staffId),
                Status = "Pending",
                BookingDate = DateTime.Now,
                TotalPrice = 0,
                Note = booking.Note,
                TestResults = new List<TestResult>()
            };

            var selectedServices = await _serviceService.GetServicesByIdsAsync(booking.SelectedServices);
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
                    TestDate = DateTime.Now,
                    SampleReceivedDate = null,
                    ResultDate = null,
                    Status = false
                };
                testBooking.TestResults.Add(testResult);
                testBooking.TotalPrice += service.Price;
            }
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    ModelState.AddModelError(string.Empty, error.ErrorMessage);
                    Console.WriteLine(error.ErrorMessage);
                }
            }
            await _bookingService.AddBookingAsync(testBooking);
            return RedirectToAction(nameof(Index));
        }

        // GET: TestBooking/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var services = await _serviceService.GetServicesAsync();
            ViewData["Services"] = services;
            ViewData["BookingId"] = booking.TestBookingId;

            var model = new BookingModels
            {
                PhoneNumber = booking.User.PhoneNumber,
                Note = booking.Note,
                SelectedServices = booking.TestResults.Select(tr => tr.ServiceId).ToList()
            };

            return View(model);
        }

        // POST: TestBooking/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, BookingModels booking)
        {
            var services = await _serviceService.GetServicesAsync();
            ViewData["Services"] = services;
            if (!ModelState.IsValid)
            {
                return View(booking);
            }

            var existingBooking = await _bookingService.GetBookingByIdAsync(id);
            if (existingBooking == null)
            {
                return NotFound();
            }

            var user = await _userService.GetUserByPhoneAsync(booking.PhoneNumber);
            if (user == null)
            {
                ModelState.AddModelError("PhoneNumber", "Phone number does not exist.");
                return View(booking);
            }

            var staffId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            await _resultService.DeleteByBookingIdAsync(id);
            await _feedbackService.DeleteFeedbacksByTestBookingIdAsync(id);

            existingBooking.UserId = user.UserId;
            existingBooking.StaffId = staffId;
            existingBooking.Note = booking.Note;
            existingBooking.BookingDate = DateTime.Now;
            existingBooking.Status = "Pending";

            var selectedServices = await _serviceService.GetServicesByIdsAsync(booking.SelectedServices);
            existingBooking.TotalPrice = selectedServices.Sum(s => s.Price);

            await _bookingService.UpdateBookingAsync(existingBooking);

            var newTestResults = new List<TestResult>();
            foreach (var service in selectedServices)
            {
                var testResult = new TestResult
                {
                    TestResultId = Guid.NewGuid(),
                    TestBookingId = existingBooking.TestBookingId,
                    ServiceId = service.ServiceId,
                    TestName = service.ServiceName,
                    TestDate = DateTime.Now,
                    Status = false,
                    ResultDetail = null,
                    SampleReceivedDate = null,
                    ResultDate = null
                };
                newTestResults.Add(testResult);
            }

            if (newTestResults.Any())
            {
                await _resultService.AddTestResultAsync(newTestResults);
            }

            return RedirectToAction(nameof(Index));
        }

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
