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
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Users
        public async Task<ActionResult<IEnumerable<User>>> Index()
        {
            return View(await _userService.GetUsersAsync());
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            //var role = User.FindFirstValue(ClaimTypes.Role);
            //if (role != "ADMIN")
            //    return Forbid("You do not have permission to create a user.");
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Username,FullName,Password,Gender,Email,PhoneNumber,Address,Dob,Degree,Image,Role")] User user)
        {
            
            var existingUser = await _userService.GetUserByEmailAsync(user.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Email already exists.");
            }

            if (ModelState.IsValid)
            {
                user.UserId = Guid.NewGuid();
                user.IsDeleted = false;
                await _userService.AddUserAsync(user);
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            //var role = User.FindFirstValue(ClaimTypes.Role);
            //if (role != "ADMIN")
            //    return Forbid("You do not have permission to edit a user.");
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userService.GetByIdAsync((Guid) id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("UserId,Username,FullName,Password,Gender,Email,PhoneNumber,Address,Dob,Degree,Image,IsDeleted,Role")] User user)
        {
            if (id != user.UserId)
            {
                return NotFound();
            }

            var existingUser = await _userService.GetByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Nếu email bị thay đổi → kiểm tra trùng email
            if (!string.Equals(user.Email, existingUser.Email, StringComparison.OrdinalIgnoreCase))
            {
                var userWithSameEmail = await _userService.GetUserByEmailAsync(user.Email);
                if (userWithSameEmail != null)
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                }
            }

            if (ModelState.IsValid)
            {
                existingUser.Username = user.Username;
                existingUser.FullName = user.FullName;
                existingUser.Gender = user.Gender;
                existingUser.Email = user.Email;
                existingUser.PhoneNumber = user.PhoneNumber;
                existingUser.Address = user.Address;
                existingUser.Dob = user.Dob;
                existingUser.Degree = user.Degree;
                existingUser.Image = user.Image;
                existingUser.IsDeleted = user.IsDeleted;
                existingUser.Role = user.Role;

                // Preserve password if empty
                if (!string.IsNullOrWhiteSpace(user.Password))
                {
                    existingUser.Password = user.Password;
                }
                await _userService.UpdateAsync(existingUser);
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            //var role = User.FindFirstValue(ClaimTypes.Role);
            //if (role != "ADMIN")
            //    return Forbid("You do not have permission to delete a user.");
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userService.GetByIdAsync((Guid)id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user != null)
            {
                await _userService.DeleteAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(Guid id)
        {
            return _userService.GetByIdAsync(id) != null;
        }
    }
}
