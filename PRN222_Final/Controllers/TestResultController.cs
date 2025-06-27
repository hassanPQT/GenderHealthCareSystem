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

        public TestResultController(ITestBookingService testBookingService)
        {
            _testBookingService = testBookingService;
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
                    // Mock test results for demonstration
                    var mockTestResults = GetMockTestResults(booking.TestBookingId);
                    
                    testResultsList.Add(new TestResultListViewModel
                    {
                        TestBookingId = booking.TestBookingId,
                        BookingNumber = $"TB{booking.TestBookingId.ToString("N")[..6].ToUpper()}",
                        PatientName = "John Doe", // Mock data - you would get this from user service
                        TestDate = booking.BookingDate,
                        Status = booking.Status,
                        TestResults = mockTestResults,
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

                // Mock test results for demonstration
                var mockTestResults = GetMockTestResults(bookingId);

                var viewModel = new TestResultListViewModel
                {
                    TestBookingId = testBooking.TestBookingId,
                    BookingNumber = $"TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}",
                    PatientName = "John Doe", // Mock data
                    TestDate = testBooking.BookingDate,
                    Status = testBooking.Status,
                    TestResults = mockTestResults,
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

                var viewModel = new TestResultCreateViewModel
                {
                    TestBookingId = bookingId,
                    TestBooking = testBooking,
                    PatientName = "John Doe", // Mock data
                    BookingNumber = $"TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}",
                    TestResults = new List<TestResultItemViewModel>
                    {
                        new TestResultItemViewModel() // Start with one empty test result
                    }
                };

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
                    model.PatientName = "John Doe"; // Mock data
                    model.BookingNumber = $"TB{testBooking.TestBookingId.ToString("N")[..6].ToUpper()}";
                    
                    TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                    return View(model);
                }

                // For now, just simulate saving test results
                // In a real implementation, you would save to database here
                
                // Update test booking status to COMPLETED
                var booking = await _testBookingService.GetTestBookingByIdAsync(model.TestBookingId);
                if (booking != null)
                {
                    booking.Status = "COMPLETED";
                    await _testBookingService.UpdateTestBookingAsync(booking);
                }

                TempData["SuccessMessage"] = "Test results have been created successfully.";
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

        // Mock data method for demonstration
        private List<PRN222_Final.Models.TestResult> GetMockTestResults(Guid bookingId)
        {
            return new List<PRN222_Final.Models.TestResult>
            {
                new PRN222_Final.Models.TestResult
                {
                    TestResultId = Guid.NewGuid(),
                    TestBookingId = bookingId,
                    TestName = "Blood Glucose",
                    ResultValue = "95",
                    ReferenceRange = "70-100",
                    Unit = "mg/dL",
                    Status = "NORMAL",
                    DoctorNotes = "Within normal range",
                    TestDate = DateTime.Now.AddDays(-1),
                    ResultDate = DateTime.Now
                },
                new PRN222_Final.Models.TestResult
                {
                    TestResultId = Guid.NewGuid(),
                    TestBookingId = bookingId,
                    TestName = "Cholesterol Total",
                    ResultValue = "220",
                    ReferenceRange = "< 200",
                    Unit = "mg/dL",
                    Status = "HIGH",
                    DoctorNotes = "Slightly elevated, recommend dietary changes",
                    TestDate = DateTime.Now.AddDays(-1),
                    ResultDate = DateTime.Now
                },
                new PRN222_Final.Models.TestResult
                {
                    TestResultId = Guid.NewGuid(),
                    TestBookingId = bookingId,
                    TestName = "Blood Pressure Systolic",
                    ResultValue = "125",
                    ReferenceRange = "90-140",
                    Unit = "mmHg",
                    Status = "NORMAL",
                    DoctorNotes = "Good blood pressure reading",
                    TestDate = DateTime.Now.AddDays(-1),
                    ResultDate = DateTime.Now
                }
            };
        }
    }
}
