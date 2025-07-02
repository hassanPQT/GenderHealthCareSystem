using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BussinessObject;
using Repository;
using Service.IServices;
using System.Security.Claims;

namespace PRN222_Final.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IStaffBookingService _bookingService;
        private readonly IUserService _userService;
        public FeedbackController(IFeedbackService feedbackService, IStaffBookingService bookingService, IUserService userService)
        {
            _feedbackService = feedbackService;
            _bookingService = bookingService;
            _userService = userService;
        }

        // GET: Feedback
        public async Task<IActionResult> Index()
        {
            return View(await _feedbackService.GetFeedbacksAsync());
        }

        // GET: Feedback/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _feedbackService.GetFeedbackByIdAsync((Guid)id);
            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // GET: Feedback/Create
        public async Task<IActionResult> Create(Guid id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userBookings = await _bookingService.GetBookingsByStaffIdAsync(userId);

            ViewData["TestBooking"] = new SelectList(userBookings, "TestBookingId", "Note", id);

            return View(new Feedback
            {
                TestBookingId = id
            });
        }

        // POST: Feedback/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Content,Rating,TestBookingId")] Feedback feedback)
        {
            feedback.FeedbackId = Guid.NewGuid();
            feedback.IsActive = true;
            feedback.PublishDate = DateTime.Now;
            feedback.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            feedback.User = await _userService.GetByIdAsync(feedback.UserId);
            feedback.TestBooking = await _bookingService.GetBookingByIdAsync(feedback.TestBookingId);

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    ModelState.AddModelError(string.Empty, error.ErrorMessage);
                    Console.WriteLine(error.ErrorMessage);
                }
            }

            if (ModelState.IsValid)
            {
                await _feedbackService.AddFeedbackAsync(feedback);
                return RedirectToAction(nameof(Index));
            }

            var bookings = await _bookingService.GetBookingsByStaffIdAsync(feedback.UserId);
            ViewData["TestBooking"] = new SelectList(bookings, "TestBookingId", "Note", feedback.TestBookingId);

            return View(feedback);
        }

        // GET: Feedback/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _feedbackService.GetFeedbackByIdAsync((Guid)id);
            if (feedback == null)
            {
                return NotFound();
            }
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userBookings = await _bookingService.GetBookingsByStaffIdAsync(userId);

            ViewData["TestBooking"] = new SelectList(userBookings, "TestBookingId", "Note");
            return View(feedback);
        }

        // POST: Feedback/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("FeedbackId,Title,Content,Rating,TestBookingId")] Feedback feedback)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userBookings = await _bookingService.GetBookingsByStaffIdAsync(userId);

            if (id != feedback.FeedbackId)
            {
                return NotFound();
            }

            var existingFeedback = await _feedbackService.GetFeedbackByIdAsync(id);
            if(existingFeedback == null)
            {
                return NotFound();
            }

            existingFeedback.Title = feedback.Title;
            existingFeedback.Content = feedback.Content;
            existingFeedback.Rating = feedback.Rating;
            existingFeedback.TestBookingId = feedback.TestBookingId;
            existingFeedback.TestBooking = await _bookingService.GetBookingByIdAsync(feedback.TestBookingId);
            existingFeedback.UserId = userId;
            existingFeedback.IsActive = true;

            if (ModelState.IsValid)
            {
                try
                {
                    await _feedbackService.UpdateFeedbackAsync(existingFeedback);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeedbackExists(feedback.FeedbackId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            

            ViewData["TestBooking"] = new SelectList(userBookings, "TestBookingId", "Note");
            return View(feedback);
        }

        // GET: Feedback/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _feedbackService.GetFeedbackByIdAsync((Guid)id);
            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // POST: Feedback/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var feedback = await _feedbackService.GetFeedbackByIdAsync(id);
            if (feedback != null)
            {
                await _feedbackService.DeleteFeedbackAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FeedbackExists(Guid id)
        {
            return _feedbackService.GetFeedbackByIdAsync(id) != null;
        }
    }
}
