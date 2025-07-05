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

namespace PRN222_Final.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IServiceServices _serviceServices;

        public ServicesController(IServiceServices serviceServices)
        {
            _serviceServices = serviceServices;
        }

        // GET: Services
        public async Task<IActionResult> Index()
        {
            return View( await _serviceServices.GetServicesAsync());
        }

        // GET: Services/ViewList - Public view for services
        public async Task<IActionResult> ViewList()
        {
            var services = _serviceServices.GetServicesAsync().Result.Where(s => s.IsActive).ToList();
            return View(services);
        }

        // GET: Services/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _serviceServices.GetServiceByIdAsync((Guid)id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // GET: Services/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Services/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ServiceId,ServiceName,Description,Price,IsActive")] BussinessObject.Service service)
        {
            if (ModelState.IsValid)
            {

                service.ServiceId = Guid.NewGuid();
                service.IsActive = true;
                await _serviceServices.AddServiceAsync(service);
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        // GET: Services/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _serviceServices.GetServiceByIdAsync((Guid)id);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }

        // POST: Services/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("ServiceId,ServiceName,Description,Price,IsActive")] BussinessObject.Service service)
        {
            if (id != service.ServiceId)
            {
                return NotFound();
            }

            //if (!ModelState.IsValid)
            //{
            //    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            //    {
            //        ModelState.AddModelError(string.Empty, error.ErrorMessage);
            //        Console.WriteLine(error.ErrorMessage);
            //    }
            //}

            if (ModelState.IsValid)
            {
                try
                {
                    service.ServiceId = id;
                    await _serviceServices.UpdateServiceAsync(service);
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        // GET: Services/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _serviceServices.GetServiceByIdAsync((Guid)id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var service = _serviceServices.GetServiceByIdAsync(id);
            if (service != null)
            {
                await _serviceServices.DeleteServiceAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ServiceExists(Guid id)
        {
            return await _serviceServices.GetServiceByIdAsync(id) != null;
        }
    }
}
