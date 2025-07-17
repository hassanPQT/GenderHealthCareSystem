using BussinessObject;
using BussinessObject.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN222_Final.Models;
using Service.IServices;
using Service.Services;
using System.Data;
using System.Web;
using TestResultEntity = BussinessObject.TestResult;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
    public class BookingController : Controller
    {
        private readonly IServiceServices _serviceServices;
        private readonly ITestBookingService _testBookingService;
        private readonly ITestResultService _testResultService;
        private readonly IUserService _userService;
		private readonly IFeedbackService _feedbackService;
		private readonly IVnPayService _vnPayService;
        private readonly IPaymentService _paymentService;
		public BookingController(IServiceServices serviceServices, ITestBookingService testBookingService, ITestResultService testResultService, IUserService userService, IVnPayService vnPayService, IPaymentService paymentService, IFeedbackService feedbackService)
		{
			_serviceServices = serviceServices;
			_testBookingService = testBookingService;
			_testResultService = testResultService;
			_userService = userService;
			_vnPayService = vnPayService;
            _paymentService = paymentService;
			_feedbackService = feedbackService;
		}

		/// <summary>
		/// Guest/Customer - Xem thông tin dịch vụ xét nghiệm, bảng giá
		/// </summary>
		public ActionResult Index()
        {
            // Get all available services for the booking form
            var services = _serviceServices.GetServicesAsync();
            var viewModel = new BookingViewModel
            {
                AvailableServices = services.Result
            };
            return View(viewModel);
        }

        /// <summary>
        /// Customer - Theo dõi kết quả xét nghiệm STIs
        /// </summary>
        public async Task<ActionResult> Details(Guid id)
        {
            try
            {
                // Get the test booking with all related data including services
                var testBooking = await _testBookingService.GetTestBookingWithDetailsAsync(id);
                
                if (testBooking == null)
                {
                    TempData["ErrorMessage"] = "Booking not found.";
                    return RedirectToAction(nameof(MyTestBookings));
                }
                
                // Check if the current user owns this booking (for security)
                var userIdString = Request.Cookies["UserId"];
                if (!string.IsNullOrEmpty(userIdString) && Guid.TryParse(userIdString, out Guid currentUserId))
                {
                    if (testBooking.UserId != currentUserId)
                    {
                        TempData["ErrorMessage"] = "You don't have permission to view this booking.";
                        return RedirectToAction(nameof(MyTestBookings));
                    }
                }
                
                // Create the view model
                var viewModel = new BookingDetailViewModel
                {
                    TestBooking = testBooking
                };
                
                // Map test results with service details
                if (testBooking.TestResults != null && testBooking.TestResults.Any())
                {
                    viewModel.TestResults = testBooking.TestResults.Select(tr => new TestResultDetailModel
                    {
                        TestResultId = tr.TestResultId,
                        TestName = tr.TestName,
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
                
                Console.WriteLine($"DEBUG: Loaded booking details - ID: {testBooking.TestBookingId}, TestResults: {testBooking.TestResults?.Count ?? 0}");
                
                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: Failed to load booking details - {ex.Message}");
                TempData["ErrorMessage"] = $"Error loading booking details: {ex.Message}";
                return RedirectToAction(nameof(MyTestBookings));
            }
        }

        /// <summary>
        /// Customer - Đặt lịch xét nghiệm
        /// </summary>
        [Authorize(Roles = UserRoles.USER)]
        public ActionResult Create()
        {
            var services = _serviceServices.GetServicesAsync();
            var viewModel = new BookingViewModel
            {
                AvailableServices = services.Result
            };
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.USER)]
		public async Task<ActionResult> Create(BookingViewModel model)
		{
			ModelState.Remove(nameof(BookingViewModel.Notes));
			ModelState.Remove(nameof(BookingViewModel.ReasonForVisit));

			try
			{
				if (!ModelState.IsValid)
				{
					model.AvailableServices = _serviceServices.GetServicesAsync().Result;
					TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
					return View("Index", model);
				}

				// Get current user ID
				var userIdString = Request.Cookies["UserId"];
				if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid currentUserId))
				{
					TempData["ErrorMessage"] = "Please login to create a booking.";
					return RedirectToAction("Login", "Account");
				}

				Console.WriteLine($"DEBUG: Authenticated user ID: {currentUserId}");

				if (model.CreateTestBooking && model.AppointmentDate.HasValue)
				{
					// Lấy danh sách dịch vụ & tính tổng tiền
					var allServices = await _serviceServices.GetServicesAsync();
					if (model.SelectedServiceIds == null || !model.SelectedServiceIds.Any())
					{
						TempData["ErrorMessage"] = "Please select at least one service.";
						model.AvailableServices = allServices;
						return View("Index", model);
					}

					var selectedServices = allServices
						.Where(s => model.SelectedServiceIds.Contains(s.ServiceId)).ToList();
					var totalPrice = selectedServices.Sum(s => s.Price);

					var testBooking = new TestBooking
					{
						TestBookingId = Guid.NewGuid(),
						UserId = currentUserId,
						BookingDate = model.AppointmentDate.Value,
						Status = "PENDING",
						Note = !string.IsNullOrEmpty(model.Notes) ? model.Notes :
							   !string.IsNullOrEmpty(model.ReasonForVisit) ? model.ReasonForVisit :
							   "Test booking scheduled",
						TotalPrice = totalPrice
					};

					Console.WriteLine($"DEBUG: Creating TestBooking ID: {testBooking.TestBookingId}, Price: {totalPrice}");
					var createdTestBooking = await _testBookingService.CreateTestBookingAsync(testBooking);

					// Tạo TestResult cho mỗi dịch vụ
					foreach (var service in selectedServices)
					{
						var testResult = new TestResultEntity()
						{
							TestResultId = Guid.NewGuid(),
							TestBookingId = createdTestBooking.TestBookingId,
							TestName = service.ServiceName,
							Status = false,
							TestDate = createdTestBooking.BookingDate,
							SampleReceivedDate = null,
							ResultDate = null,
							ResultDetail = "Test pending - results will be available soon",
							ServiceId = service.ServiceId
						};

						await _testResultService.CreateTestResultAsync(testResult);
						Console.WriteLine($"DEBUG: Created TestResult for Service: {service.ServiceName}");
					}

					// Chỉ gọi thanh toán sau khi đã hoàn tất tạo booking & test results

					var payment = new Payment
					{
						PaymentId = Guid.NewGuid(),
						PaymentDate = DateOnly.FromDateTime(DateTime.Now),
						PaymentMethod = model.PaymentMethod,
						PaymentPrice = createdTestBooking.TotalPrice,
						TestBookingId = createdTestBooking.TestBookingId,
						Status = Statuss.PENDING.ToString()
					};

					await _paymentService.CreatePaymentAsync(payment);
					if (model.PaymentMethod == "VNPay")
					{
						var paymentInfo = new PaymentInformationModel
						{
							Amount = createdTestBooking.TotalPrice,
							OrderType = "billpayment",
							OrderDescription = $"paymentfortestbooking_{createdTestBooking.TestBookingId}",
							Name = "Booking Test",
							OrderId = createdTestBooking.TestBookingId.ToString()
						};

						Console.WriteLine("DEBUG: PaymentInformationModel:");
						Console.WriteLine($"  Amount: {paymentInfo.Amount}");
						Console.WriteLine($"  OrderDescription: {paymentInfo.OrderDescription}");

						// Có thể set txnRef là chính BookingId để sau map lại
						var paymentUrl = _vnPayService.CreatePaymentUrl(paymentInfo, HttpContext, "TESTBOOKING");
						Console.WriteLine("VNPay URL: " + paymentUrl);

						return Redirect(paymentUrl);
					}
					else
					{
						TempData["SuccessMessage"] = "Đặt lịch thành công! Vui lòng thanh toán tại quầy.";
						return RedirectToAction(nameof(MyTestBookings));
					}
				}

				TempData["SuccessMessage"] = "Booking created successfully!";
				return View("Index", model);
			}
			catch (Exception ex)
			{
				TempData["ErrorMessage"] = $"Error creating booking: {ex.Message}";
				model.AvailableServices = await _serviceServices.GetServicesAsync();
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

        /// <summary>
        /// Customer - Theo dõi kết quả xét nghiệm STIs (My Bookings)
        /// </summary>
        [Authorize(Roles = UserRoles.USER)]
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
                var feedbackMap = testBookings.ToDictionary(
                    b => b.TestBookingId,
                    b => b.Feedback != null
                );

                ViewBag.FeedbackMap = feedbackMap;
                return View(testBookings);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving test bookings: {ex.Message}";
                return View(new List<TestBooking>());
            }
        }

        /// <summary>
        /// Customer - Xem chi tiết kết quả xét nghiệm
        /// </summary>
        [Authorize(Roles = UserRoles.USER)]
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

        /// <summary>
        /// Customer - Hủy đặt lịch xét nghiệm
        /// </summary>
        [Authorize(Roles = UserRoles.USER)]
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

        /// <summary>
        /// Customer - Cập nhật kết quả xét nghiệm (demo)
        /// </summary>
        [Authorize(Roles = UserRoles.USER)]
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

        /// <summary>
        /// Customer - Hoàn thành kết quả xét nghiệm (demo)
        /// </summary>
        [Authorize(Roles = UserRoles.USER)]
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

        /// <summary>
        /// Customer - Xử lý callback thanh toán VNPay
        /// </summary>
		[HttpGet]
		public async Task<IActionResult> PaymentCallbackVnpayAsync()
		{
			var response = _vnPayService.HandlePaymentCallback(Request.Query);
			if (response.Success)
			{
				// ✅ parse BookingId từ orderId
				if (Guid.TryParse(response.OrderId, out var bookingId))
				{
					// lấy Payment theo TestBookingId
					var payment = await _paymentService.GetPaymentByBookingIdAsync(bookingId);
					if (payment != null)
					{
						payment.Status = Statuss.COMPLETE.ToString();
						await _paymentService.UpdatePaymentAsync(payment);
					}
				}

				TempData["SuccessMessage"] = "Thanh toán thành công!";
				return RedirectToAction("MyTestBookings", "Booking");
			}
			else
			{
				TempData["ErrorMessage"] = "Thanh toán thất bại!";
				return RedirectToAction("MyTestBookings", "Booking");
			}
		}

        /// <summary>
        /// Customer - Thử lại thanh toán cho đặt xét nghiệm
        /// </summary>
		[HttpGet]
        [Authorize(Roles = UserRoles.USER)]
		public async Task<IActionResult> RetryTestBookingPayment(Guid testBookingId)
		{
			var testBooking = await _testBookingService.GetTestBookingByIdAsync(testBookingId);
			if (testBooking == null)
			{
				TempData["ErrorMessage"] = "Test Booking không tồn tại.";
				return RedirectToAction(nameof(MyTestBookings));
			}

			var payment = await _paymentService.GetPaymentByBookingIdAsync(testBookingId);
			if (payment == null)
			{
				TempData["ErrorMessage"] = "Không tìm thấy thông tin thanh toán cho Test Booking.";
				return RedirectToAction(nameof(MyTestBookings));
			}

			if (payment.Status == Statuss.COMPLETE.ToString())
			{
				TempData["SuccessMessage"] = "Đơn đã được thanh toán rồi.";
				return RedirectToAction(nameof(MyTestBookings));
			}

			var paymentInfo = new PaymentInformationModel
			{
				Amount = payment.PaymentPrice,
				OrderType = "billpayment",
				OrderDescription = $"paymentfortestbooking_{testBookingId}",
				Name = "Booking Test",
				OrderId = testBookingId.ToString()
			};

			var paymentUrl = _vnPayService.CreatePaymentUrl(paymentInfo, HttpContext, "TESTBOOKING");
			return Redirect(paymentUrl);
		}
	}
}
