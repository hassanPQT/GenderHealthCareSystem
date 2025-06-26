using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BussinessObject;
using Service.IServices;

namespace PRN222_Final.Controllers
{
    public class BookingController : Controller
    {
        // You can inject services here when they're available
        // private readonly IAppointmentService _appointmentService;
        // private readonly ITestBookingService _testBookingService;
        
        // public BookingController(IAppointmentService appointmentService, ITestBookingService testBookingService)
        // {
        //     _appointmentService = appointmentService;
        //     _testBookingService = testBookingService;
        // }

        // GET: BookingController
        public ActionResult Index()
        {
            // TODO: Display list of user's bookings/appointments
            return View();
        }

        // GET: BookingController/Details/5
        public ActionResult Details(int id)
        {
            // TODO: Show booking details
            return View();
        }

        // GET: BookingController/Create
        public ActionResult Create()
        {
            // TODO: Show booking form
            return View();
        }

        // POST: BookingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: BookingController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: BookingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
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

        // GET: BookingController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: BookingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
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
    }
}
