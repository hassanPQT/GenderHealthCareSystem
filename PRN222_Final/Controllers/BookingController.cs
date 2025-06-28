using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BussinessObject;
using Service.IServices;
using PRN222_Final.Models;
using TestResultEntity = BussinessObject.TestResult;

namespace PRN222_Final.Controllers
{
    public class BookingController : Controller
    {
        private readonly IServiceServices _serviceServices;
        private readonly ITestBookingService _testBookingService;
        private readonly ITestResultService _testResultService;
        private readonly IUserService _userService;

        public BookingController(IServiceServices serviceServices, ITestBookingService testBookingService, ITestResultService testResultService, IUserService userService)
        {
            _serviceServices = serviceServices;
            _testBookingService = testBookingService;
            _testResultService = testResultService;
            _userService = userService;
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
            ModelState.Remove(nameof(BookingViewModel.Symptoms));
            ModelState.Remove(nameof(BookingViewModel.Notes));
            ModelState.Remove(nameof(BookingViewModel.ReasonForVisit));

            try
            {
                
                if (!ModelState.IsValid)
                {
                    model.AvailableServices = _serviceServices.GetServices();
                    TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                    return View("Index", model);
                }

                // Get current user ID from session/cookies or claims
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to create a booking.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }
                
                Console.WriteLine($"DEBUG: Using authenticated user ID: {currentUserId}");
                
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

                    Console.WriteLine($"DEBUG: Creating TestBooking - ID: {testBooking.TestBookingId}, UserId: {testBooking.UserId}, Date: {testBooking.BookingDate}, Status: {testBooking.Status}, Price: {testBooking.TotalPrice}");

                    var createdTestBooking = await _testBookingService.CreateTestBookingAsync(testBooking);
                    
                    // Create initial TestResults for each selected service
                    if (model.SelectedServiceIds != null && model.SelectedServiceIds.Any())
                    {
                        var selectedServices = model.AvailableServices.Where(s => model.SelectedServiceIds.Contains(s.ServiceId)).ToList();
                        
                        foreach (var service in selectedServices)
                        {
                            // Create a placeholder TestResult for each service
                            var testResult = new TestResultEntity()
                            {
                                TestResultId = Guid.NewGuid(),
                                TestBookingId = createdTestBooking.TestBookingId,
                                TestName = service.ServiceName,
                                Status = false, // Pending result
                                TestDate = createdTestBooking.BookingDate,
                                SampleReceivedDate = null, // Will be set when sample is received
                                ResultDate = null, // Will be set when result is available
                                ResultDetail = "Test pending - results will be available soon",
                                ServiceId = service.ServiceId,
                            };
                            
                            await _testResultService.CreateTestResultAsync(testResult);
                            Console.WriteLine($"DEBUG: Created TestResult for Service: {service.ServiceName}, ServiceId: {service.ServiceId}");
                        }
                    }
                    
                    // Store the booking ID in TempData for confirmation page
                    TempData["TestBookingId"] = createdTestBooking.TestBookingId.ToString();
                    TempData["BookingNumber"] = $"TB{createdTestBooking.TestBookingId.ToString("N")[..6].ToUpper()}";
                    TempData["SuccessMessage"] = "Booking created successfully!";
                    
                    return RedirectToAction("TestBookingDetails", new { id = createdTestBooking.TestBookingId });
                }

                // TODO: Process payment
                // TODO: Send confirmation email
                
                TempData["SuccessMessage"] = "Booking created successfully!";
                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating booking: {ex.Message}";
                
                // Reload services if there's an error
                model.AvailableServices = _serviceServices.GetServices();
                return View("Index", model);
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
        [Authorize]
        public async Task<ActionResult> MyTestBookings()
        {
            try
            {
                // Get current user ID from session/cookies or claims
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to view your test bookings.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }
                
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
        [Authorize]
        public async Task<ActionResult> TestBookingDetails(Guid id)
        {
            try
            {
                // Get current user ID to ensure user can only view their own bookings
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to view test booking details.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }

                var testBooking = await _testBookingService.GetTestBookingByIdAsync(id);
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Test booking not found.";
                    return RedirectToAction(nameof(MyTestBookings));
                }

                // Ensure the booking belongs to the current user
                if (testBooking.UserId != currentUserId)
                {
                    TempData["ErrorMessage"] = "You are not authorized to view this test booking.";
                    return RedirectToAction(nameof(MyTestBookings));
                }

                // Load test results for this booking
                var testResults = await _testResultService.GetTestResultsByBookingIdAsync(id);
                testBooking.TestResults = testResults.ToList();

                return View(testBooking);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test booking: {ex.Message}";
                return RedirectToAction(nameof(MyTestBookings));
            }
        }

        // POST: Cancel TestBooking
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> CancelBooking(Guid id)
        {
            try
            {
                // Get current user ID to ensure user can only cancel their own bookings
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to cancel test booking.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }

                var testBooking = await _testBookingService.GetTestBookingByIdAsync(id);
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Test booking not found.";
                    return RedirectToAction(nameof(MyTestBookings));
                }

                // Ensure the booking belongs to the current user
                if (testBooking.UserId != currentUserId)
                {
                    TempData["ErrorMessage"] = "You are not authorized to cancel this test booking.";
                    return RedirectToAction(nameof(MyTestBookings));
                }

                // Check if booking can be cancelled
                if (testBooking.Status != "PENDING")
                {
                    TempData["ErrorMessage"] = "Only pending bookings can be cancelled.";
                    return RedirectToAction(nameof(TestBookingDetails), new { id = id });
                }

                // Update booking status to cancelled
                testBooking.Status = "CANCELLED";
                await _testBookingService.UpdateTestBookingAsync(testBooking);

                TempData["SuccessMessage"] = "Test booking has been cancelled successfully.";
                return RedirectToAction(nameof(TestBookingDetails), new { id = id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error cancelling test booking: {ex.Message}";
                return RedirectToAction(nameof(MyTestBookings));
            }
        }

        // GET: Update Test Result (for demonstration)
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> UpdateTestResult(Guid testResultId, string resultDetail, bool isCompleted = false)
        {
            try
            {
                var testResult = await _testResultService.GetTestResultByIdAsync(testResultId);
                if (testResult == null)
                {
                    TempData["ErrorMessage"] = "Test result not found.";
                    return RedirectToAction(nameof(MyTestBookings));
                }

                // Update the test result
                testResult.ResultDetail = !string.IsNullOrEmpty(resultDetail) ? resultDetail : testResult.ResultDetail;
                testResult.Status = isCompleted;
                
                if (isCompleted && !testResult.ResultDate.HasValue)
                {
                    testResult.ResultDate = DateTime.Now;
                }
                
                if (!testResult.SampleReceivedDate.HasValue)
                {
                    testResult.SampleReceivedDate = DateTime.Now.AddDays(-1); // Simulate sample received yesterday
                }

                await _testResultService.UpdateTestResultAsync(testResult);

                TempData["SuccessMessage"] = "Test result updated successfully.";
                return RedirectToAction(nameof(TestBookingDetails), new { id = testResult.TestBookingId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating test result: {ex.Message}";
                return RedirectToAction(nameof(MyTestBookings));
            }
        }

        // Demo action to simulate completing a test result
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> CompleteTestResult(Guid testResultId)
        {
            try
            {
                var testResult = await _testResultService.GetTestResultByIdAsync(testResultId);
                if (testResult == null)
                {
                    TempData["ErrorMessage"] = "Test result not found.";
                    return RedirectToAction(nameof(MyTestBookings));
                }

                // Simulate completing the test with sample results
                testResult.Status = true;
                testResult.ResultDate = DateTime.Now;
                testResult.SampleReceivedDate = DateTime.Now.AddDays(-1);
                testResult.ResultDetail = $"Test completed successfully. Normal ranges detected for {testResult.TestName}. All parameters within acceptable limits.";

                await _testResultService.UpdateTestResultAsync(testResult);

                TempData["SuccessMessage"] = $"Test result for {testResult.TestName} has been completed.";
                return RedirectToAction(nameof(TestBookingDetails), new { id = testResult.TestBookingId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error completing test result: {ex.Message}";
                return RedirectToAction(nameof(MyTestBookings));
            }
        }
    }
}
