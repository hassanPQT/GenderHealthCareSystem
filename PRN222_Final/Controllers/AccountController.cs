using BussinessObject;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PRN222_Final.Model;
using PRN222_Final.Models;
using Repository;
using Service.IServices;
using Service.Services;
using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PRN222_Final.Controllers
{
	[Route("Account")]
	public class AccountController : Controller
    {
		private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
		public AccountController(IUserService userService, IConfiguration configuration)
        {
			_userService = userService;
            _configuration = configuration;
		}

		[HttpGet("Login")]
		public IActionResult Login()
        {
            // If user is already logged in, redirect to home
            if (Request.Cookies["UserEmail"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

		[HttpPost("Login")]
		public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TODO: De sau nay cho ADMIN 
            //var appEmail = _configuration["Account:AppEmail"];
            //var appPassword = _configuration["Account:AppPassword"];
            var user = await _userService.GetUserByEmail(model.Email);
            if (user == null) return View(model);

            // Validate credentials
            if (model.Email == user.Email && model.Password == user.Password)
            {
                // Claims-based authentication
                var claimsIdentity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
					new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())
				}, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                var cookieOptions = new CookieOptions
                {
                    Expires = model.RememberMe ? DateTime.Now.AddDays(30) : DateTime.Now.AddHours(1),
                    HttpOnly = true,
                    IsEssential = true
                };
                Response.Cookies.Append("UserEmail", model.Email, cookieOptions);
                Response.Cookies.Append("UserName", user.Username, cookieOptions);
				Response.Cookies.Append("UserId", user.UserId.ToString(), cookieOptions);

				return RedirectToAction("Index", "Home");
            }

            // If login fails
            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }

		[HttpGet("Register")]
		public IActionResult Register()
        {
            return View();
        }

		[HttpPost("Register")]
		public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
				if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _userService.GetUserByEmail(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Email is already registered.");
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                return View(model);
            }

            var user = new User
            {
                Email = model.Email,
                Username = model.Username,
                FullName = model.FullName,
                Password = model.Password,
                Role = "User",
                Image = "default-avatar.png",
                Degree = "None",
                IsDeleted = false
            };

            await _userService.AddConsultantAsync(user);

            return RedirectToAction("Login");
        }

		[HttpGet("Logout")]
		public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserEmail");
            Response.Cookies.Delete("UserName");
            // Sign out from authentication
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

		[HttpGet("GoogleLogin")]
		public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties 
            { 
                RedirectUri = Url.Action("GoogleResponse"),
                Items =
                {
                    { "scheme", "Google" }
                }
            };
            return Challenge(properties, "Google");
        }

		[HttpGet("GoogleResponse")]
		public async Task<IActionResult> GoogleResponse()
        {
            try
            {
                var result = await HttpContext.AuthenticateAsync("Google");
                if (!result.Succeeded)
                {
                    return RedirectToAction("Login");
                }

                var claims = result.Principal.Claims;
                var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
                var picture = claims.FirstOrDefault(c => c.Type == "picture")?.Value;

				var accessToken = result.Properties.GetTokenValue("access_token");
				var refreshToken = result.Properties.GetTokenValue("refresh_token");
				var expiry = result.Properties.GetTokenValue("expires_at");

				HttpContext.Session.SetString("GoogleAccessToken", accessToken ?? "");
				HttpContext.Session.SetString("GoogleRefreshToken", refreshToken ?? "");
				HttpContext.Session.SetString("TokenExpireAt", expiry ?? "");

				if (string.IsNullOrEmpty(email))
                {
                    return RedirectToAction("Login");
                }

                var user = await _userService.GetUserByEmail(email);
                if (user == null)
                {
                    user = new User
                    {
                        Email = email,
                        Username = email.Split('@')[0],
                        FullName = name,
                        Password = Guid.NewGuid().ToString(),
                        Role = "User",
                        Image = picture ?? "default-avatar.png",
                        Degree = "None",
                        IsDeleted = false
                    };
                    await _userService.AddConsultantAsync(user);
                }

                // Create claims
                var claimsIdentity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
					new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())
				}, CookieAuthenticationDefaults.AuthenticationScheme);

                // Sign in
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    IsEssential = true
                };
                Response.Cookies.Append("UserEmail", email, cookieOptions);
                Response.Cookies.Append("UserName", user.Username, cookieOptions);
				Response.Cookies.Append("UserId", user.UserId.ToString(), cookieOptions);



				return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Login");
            }
        }

		[Authorize]
		[HttpGet("Profile")]
        public async Task<IActionResult> Profile()
		{
			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
			if (userIdClaim == null) return Unauthorized();

			if (!Guid.TryParse(userIdClaim.Value, out Guid userId))
				return BadRequest("Invalid user ID in token");
			var user = await _userService.FindAccountById(userId);
			if (user == null) return NotFound();

			var profile = new ProfileModel
			{
				Id = user.UserId,
				FullName = user.FullName,
				Gender = user.Gender,
				Email = user.Email,
				PhoneNumber = user.PhoneNumber,
				Address = user.Address,
				Dob = user.Dob,
				Image = user.Image
			};

			return View("Profile", profile);
		}

        [HttpPost("update-profile")]
		public async Task<IActionResult> UpdateProfile(ProfileModel model)
		{
			if (!ModelState.IsValid)
				if (!ModelState.IsValid)
				{
					return View("Profile", model);
				}

			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
			if (userIdClaim == null) return Unauthorized();

			var userId = Guid.Parse(userIdClaim.Value);
			var user = await _userService.FindAccountById(userId);
			if (user == null) return NotFound();


			// Nếu có file được upload
			if (model.File != null && model.File.Length > 0)
			{
				// Tạo tên file duy nhất
				var fileName = Guid.NewGuid() + Path.GetExtension(model.File.FileName);
				var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "uploads");

				// Tạo thư mục nếu chưa có
				if (!Directory.Exists(uploadPath))
				{
					Directory.CreateDirectory(uploadPath);
				}

				var filePath = Path.Combine(uploadPath, fileName);
				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await model.File.CopyToAsync(stream);
				}

				user.Image = fileName; 
			}

			user.FullName = model.FullName;
			user.Gender = model.Gender;
			user.Email = model.Email;
			user.PhoneNumber = model.PhoneNumber;
			user.Address = model.Address;
			user.Dob = model.Dob;

			var updatedUser = await _userService.UpdateAccount(user);
			if (updatedUser == null)
			{
				ModelState.AddModelError("", "Failed to update profile.");
				return View("Profile", model);
			}

			return RedirectToAction("Profile", new { id = updatedUser.UserId });
		}
	}
}
