using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BussinessObject;
using Service.IServices;
using PRN222_Final.Models;

namespace PRN222_Final.Controllers
{
    public class BookingController : Controller
    {
        private readonly IServiceServices _serviceServices;
        private readonly ITestBookingService _testBookingService;

        public BookingController(IServiceServices serviceServices, ITestBookingService testBookingService)
        {
            _serviceServices = serviceServices;
            _testBookingService = testBookingService;
        }

        // GET: BookingController
        public ActionResult Index()
        {
            // Get all available services for the booking form
            var services = _serviceServices.GetServices();
            var viewModel = new BookingViewModel
            {
                AvailableServices = services
            };
            return View(viewModel);
        }

        // GET: BookingController/Details/5
        public ActionResult Details(int id)
        {
            // TODO: Show booking details
            return View();
        }

        public ActionResult Create()
        {
            // Get all available services for the booking form
            var services = _serviceServices.GetServices();
            var viewModel = new BookingViewModel
            {
                AvailableServices = services
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<ActionResult> Create(BookingViewModel model)
        {
            try
            {
                // Validate the model
                if (!ModelState.IsValid)
                {
                    model.AvailableServices = _serviceServices.GetServices();
                    return View(model);
                }

                // For now, we'll use a hardcoded user ID - in a real app, get this from session/authentication
                var currentUserId = Guid.Parse("11111111-1111-1111-1111-111111111111"); // This should come from authenticated user
                
                // Create TestBooking if requested
                if (model.CreateTestBooking && model.AppointmentDate.HasValue)
                {
                    var testBooking = new TestBooking
                    {
                        TestBookingId = Guid.NewGuid(),
                        UserId = currentUserId,
                        BookingDate = model.AppointmentDate.Value,
                        Status = "PENDING",
                        Note = !string.IsNullOrEmpty(model.Notes) ? model.Notes : 
                               !string.IsNullOrEmpty(model.ReasonForVisit) ? model.ReasonForVisit : 
                               "Muốn xét nghiệm sớm trong buổi sáng",
                        TotalPrice = (double)model.TotalAmount
                    };

                    var createdTestBooking = await _testBookingService.CreateTestBookingAsync(testBooking);
                    
                    // Store the booking ID in TempData for confirmation page
                    TempData["TestBookingId"] = createdTestBooking.TestBookingId.ToString();
                    TempData["BookingNumber"] = $"TB{createdTestBooking.TestBookingId.ToString("N")[..6].ToUpper()}";
                }

                // TODO: Process payment
                // TODO: Send confirmation email
                
                TempData["SuccessMessage"] = "Booking created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error (in a real app, use a logging framework)
                TempData["ErrorMessage"] = $"Error creating booking: {ex.Message}";
                
                // Reload services if there's an error
                model.AvailableServices = _serviceServices.GetServices();
                return View(model);
            }
        }

        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TestBookings for current user
        public async Task<ActionResult> MyTestBookings()
        {
            try
            {
                var currentUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
                
                var testBookings = await _testBookingService.GetTestBookingsByUserIdAsync(currentUserId);
                return View(testBookings);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test bookings: {ex.Message}";
                return View(new List<TestBooking>());
            }
        }

        // GET: TestBooking details
        public async Task<ActionResult> TestBookingDetails(Guid id)
        {
            try
            {
                var testBooking = await _testBookingService.GetTestBookingByIdAsync(id);
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Test booking not found.";
                    return RedirectToAction(nameof(MyTestBookings));
                }
                return View(testBooking);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test booking: {ex.Message}";
                return RedirectToAction(nameof(MyTestBookings));
            }
        }
    }
}
