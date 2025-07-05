using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BussinessObject;
using Service.IServices;
using PRN222_Final.Models;

namespace PRN222_Final.Controllers
{
    [Authorize]
    public class TestResultController : Controller
    {
        private readonly ITestBookingService _testBookingService;
        private readonly ITestResultService _testResultService;
        private readonly IUserService _userService;

        public TestResultController(ITestBookingService testBookingService, ITestResultService testResultService, IUserService userService)
        {
            _testBookingService = testBookingService;
            _testResultService = testResultService;
            _userService = userService;
        }

        // GET: TestResult
        public async Task<ActionResult> Index()
        {
            try
            {
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to view test results.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }

                // Get test bookings for the current user
                var testBookings = await _testBookingService.GetTestBookingsByUserIdAsync(currentUserId);
                var testResultsList = new List<TestResultListViewModel>();

                foreach (var booking in testBookings.Where(b => b.Status == "COMPLETED"))
                {
                    // Get actual test results from the database
                    var testResults = await _testResultService.GetTestResultsByBookingIdAsync(booking.TestBookingId);
                    
                    testResultsList.Add(new TestResultListViewModel
                    {
                        TestBookingId = booking.TestBookingId,
                        BookingNumber = $"TB{booking.TestBookingId.ToString("N")[..6].ToUpper()}",
                        PatientName = "Patient", // You can get this from user service if needed
                        TestDate = booking.BookingDate,
                        SampleReceivedDate = testResults.FirstOrDefault()?.SampleReceivedDate,
                        ResultDate = testResults.FirstOrDefault()?.ResultDate,
                        Status = testResults.Any() && testResults.All(r => r.Status),
                        ServiceId = testResults.FirstOrDefault()?.ServiceId ?? Guid.Empty,
                        TestResults = testResults.ToList(),
                        TestBooking = booking
                    });
                }

                return View(testResultsList);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test results: {ex.Message}";
                return View(new List<TestResultListViewModel>());
            }
        }

        // GET: TestResult/Details/5
        public async Task<ActionResult> Details(Guid bookingId)
        {
            try
            {
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to view test results.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }

                var testBooking = await _testBookingService.GetTestBookingByIdAsync(bookingId);
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Test booking not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Ensure the booking belongs to the current user
                if (testBooking.UserId != currentUserId)
                {
                    TempData["ErrorMessage"] = "You are not authorized to view these test results.";
                    return RedirectToAction(nameof(Index));
                }

                // Get actual test results from the database
                var testResults = await _testResultService.GetTestResultsByBookingIdAsync(bookingId);

                var viewModel = new TestResultListViewModel
                {
                    TestBookingId = testBooking.TestBookingId,
                    BookingNumber = $"TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}",
                    PatientName = "Patient", // You can get this from user service if needed
                    TestDate = testBooking.BookingDate,
                    SampleReceivedDate = testResults.FirstOrDefault()?.SampleReceivedDate,
                    ResultDate = testResults.FirstOrDefault()?.ResultDate,
                    Status = testResults.Any() && testResults.All(r => r.Status),
                    ServiceId = testResults.FirstOrDefault()?.ServiceId ?? Guid.Empty,
                    TestResults = testResults.ToList(),
                    TestBooking = testBooking
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test results: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: TestResult/Create (for staff/admin only)
        public async Task<ActionResult> Create(Guid bookingId)
        {
            try
            {
                var testBooking = await _testBookingService.GetTestBookingByIdAsync(bookingId);
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Test booking not found.";
                    return RedirectToAction("MyTestBookings", "Booking");
                }

                // Get existing test results for this booking
                var existingResults = await _testResultService.GetTestResultsByBookingIdAsync(bookingId);

                var viewModel = new TestResultCreateViewModel
                {
                    TestBookingId = bookingId,
                    TestBooking = testBooking,
                    PatientName = "Patient", // You can get this from user service
                    BookingNumber = $"TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}",
                    TestResults = existingResults.Select(r => new TestResultItemViewModel
                    {
                        TestName = r.TestName,
                        ResultDetail = r.ResultDetail,
                        TestDate = r.TestDate,
                        SampleReceivedDate = r.SampleReceivedDate,
                        ResultDate = r.ResultDate,
                        Status = r.Status,
                        ServiceId = r.ServiceId,
                        TestBookingId = r.TestBookingId
                    }).ToList()
                };

                // If no existing results, add one empty template
                if (!viewModel.TestResults.Any())
                {
                    viewModel.TestResults.Add(new TestResultItemViewModel
                    {
                        TestBookingId = bookingId,
                        TestDate = testBooking.BookingDate,
                        SampleReceivedDate = DateTime.Now.AddDays(-1), // Default to yesterday
                        ResultDate = DateTime.Now
                    });
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading test booking: {ex.Message}";
                return RedirectToAction("MyTestBookings", "Booking");
            }
        }

        // POST: TestResult/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(TestResultCreateViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Reload the test booking data
                    var testBooking = await _testBookingService.GetTestBookingByIdAsync(model.TestBookingId);
                    model.TestBooking = testBooking;
                    model.PatientName = "Patient"; // You can get this from user service
                    model.BookingNumber = $"TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}";
                    
                    TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                    return View(model);
                }

                // Save or update test results
                foreach (var testResultItem in model.TestResults)
                {
                    // Check if this is an update or new result
                    var existingResults = await _testResultService.GetTestResultsByBookingIdAsync(model.TestBookingId);
                    var existingResult = existingResults.FirstOrDefault(r => r.TestName == testResultItem.TestName);

                    if (existingResult != null)
                    {
                        // Update existing result
                        existingResult.ResultDetail = testResultItem.ResultDetail;
                        existingResult.TestDate = testResultItem.TestDate;
                        existingResult.SampleReceivedDate = testResultItem.SampleReceivedDate;
                        existingResult.ResultDate = testResultItem.ResultDate;
                        existingResult.Status = testResultItem.Status;
                        existingResult.ServiceId = testResultItem.ServiceId;

                        await _testResultService.UpdateTestResultAsync(existingResult);
                    }
                    else
                    {
                        // Create new result
                        var newTestResult = new TestResult
                        {
                            TestResultId = Guid.NewGuid(),
                            TestBookingId = model.TestBookingId,
                            TestName = testResultItem.TestName,
                            ResultDetail = testResultItem.ResultDetail,
                            TestDate = testResultItem.TestDate,
                            SampleReceivedDate = testResultItem.SampleReceivedDate,
                            ResultDate = testResultItem.ResultDate,
                            Status = testResultItem.Status,
                            ServiceId = testResultItem.ServiceId
                        };

                        await _testResultService.CreateTestResultAsync(newTestResult);
                    }
                }
                
                // Update test booking status to COMPLETED if all results are completed
                var booking = await _testBookingService.GetTestBookingByIdAsync(model.TestBookingId);
                if (booking != null && model.TestResults.All(r => r.Status))
                {
                    booking.Status = "COMPLETED";
                    await _testBookingService.UpdateTestBookingAsync(booking);
                }

                TempData["SuccessMessage"] = "Test results have been saved successfully.";
                return RedirectToAction(nameof(Details), new { bookingId = model.TestBookingId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating test results: {ex.Message}";
                return View(model);
            }
        }

        // GET: TestResult/DownloadReport
        public async Task<ActionResult> DownloadReport(Guid bookingId)
        {
            try
            {
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["ErrorMessage"] = "Please login to download test report.";
                    return RedirectToAction("Login", "Account");
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    TempData["ErrorMessage"] = "Invalid user session.";
                    return RedirectToAction("Login", "Account");
                }

                var testBooking = await _testBookingService.GetTestBookingByIdAsync(bookingId);
                if (testBooking == null || testBooking.UserId != currentUserId)
                {
                    TempData["ErrorMessage"] = "You are not authorized to download this report.";
                    return RedirectToAction(nameof(Index));
                }

                // For now, redirect to details page with info message
                // TODO: Implement PDF generation
                TempData["InfoMessage"] = "PDF download feature will be available soon. You can print this page for now.";
                return RedirectToAction(nameof(Details), new { bookingId = bookingId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error downloading report: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: TestResult/Edit/{testResultId}
        public async Task<ActionResult> Edit(Guid testResultId)
        {
            try
            {
                var testResult = await _testResultService.GetTestResultByIdAsync(testResultId);
                if (testResult == null)
                {
                    TempData["ErrorMessage"] = "Test result not found.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new TestResultViewModel
                {
                    TestResultId = testResult.TestResultId,
                    TestBookingId = testResult.TestBookingId,
                    TestName = testResult.TestName,
                    ResultDetail = testResult.ResultDetail,
                    TestDate = testResult.TestDate,
                    SampleReceivedDate = testResult.SampleReceivedDate,
                    ResultDate = testResult.ResultDate,
                    Status = testResult.Status,
                    ServiceId = testResult.ServiceId
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading test result: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: TestResult/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(TestResultViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                if (!model.TestResultId.HasValue)
                {
                    TempData["ErrorMessage"] = "Invalid test result ID.";
                    return RedirectToAction(nameof(Index));
                }

                var testResult = await _testResultService.GetTestResultByIdAsync(model.TestResultId.Value);
                if (testResult == null)
                {
                    TempData["ErrorMessage"] = "Test result not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Update test result
                testResult.TestName = model.TestName;
                testResult.ResultDetail = model.ResultDetail;
                testResult.TestDate = model.TestDate;
                testResult.SampleReceivedDate = model.SampleReceivedDate;
                testResult.ResultDate = model.ResultDate;
                testResult.Status = model.Status;
                testResult.ServiceId = model.ServiceId;

                await _testResultService.UpdateTestResultAsync(testResult);

                TempData["SuccessMessage"] = "Test result updated successfully.";
                return RedirectToAction(nameof(Details), new { bookingId = testResult.TestBookingId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating test result: {ex.Message}";
                return View(model);
            }
        }

        // POST: TestResult/Delete/{testResultId}
        [HttpPost]
        public async Task<ActionResult> Delete(Guid testResultId)
        {
            try
            {
                var testResult = await _testResultService.GetTestResultByIdAsync(testResultId);
                if (testResult == null)
                {
                    TempData["ErrorMessage"] = "Test result not found.";
                    return RedirectToAction(nameof(Index));
                }

                var bookingId = testResult.TestBookingId;
                await _testResultService.DeleteTestResultAsync(testResultId);

                TempData["SuccessMessage"] = "Test result deleted successfully.";
                return RedirectToAction(nameof(Details), new { bookingId = bookingId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting test result: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: TestResult/GetTestResultsByBookingId (AJAX endpoint)
        [HttpGet]
        public async Task<IActionResult> GetTestResultsByBookingId(Guid bookingId)
        {
            try
            {
                var userIdString = Request.Cookies["UserId"];
                if (string.IsNullOrEmpty(userIdString))
                {
                    return Json(new { error = "Please login to view test results." });
                }

                if (!Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    return Json(new { error = "Invalid user session." });
                }

                // Verify the booking belongs to the current user
                var testBooking = await _testBookingService.GetTestBookingByIdAsync(bookingId);
                if (testBooking == null || testBooking.UserId != currentUserId)
                {
                    return Json(new { error = "You are not authorized to view these test results." });
                }

                // Get test results for this booking
                var testResults = await _testResultService.GetTestResultsByBookingIdAsync(bookingId);
                
                // Map to a simplified object for JSON response
                var results = testResults.Select(r => new
                {
                    testResultId = r.TestResultId,
                    testName = r.TestName,
                    resultDetail = r.ResultDetail,
                    testDate = r.TestDate,
                    sampleReceivedDate = r.SampleReceivedDate,
                    resultDate = r.ResultDate,
                    status = r.Status,
                    serviceId = r.ServiceId,
                    testBookingId = r.TestBookingId
                }).ToList();

                return Json(results);
            }
            catch (Exception ex)
            {
                return Json(new { error = $"Error retrieving test results: {ex.Message}" });
            }
        }

    }
}
