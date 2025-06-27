using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PRN222_Final.Models;
using System;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.Tasks;
using Repository;
using BussinessObject;
using System.Linq;
using System.Diagnostics;

namespace PRN222_Final.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AccountController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If user is already logged in, redirect to home
            if (Request.Cookies["UserEmail"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TODO: De sau nay cho ADMIN 
            //var appEmail = _configuration["Account:AppEmail"];
            //var appPassword = _configuration["Account:AppPassword"];
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);
            if (user == null) return View(model);

            // Validate credentials
            if (model.Email == user.Email && model.Password == user.Password)
            {
                // Claims-based authentication
                var claimsIdentity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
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

                return RedirectToAction("Index", "Home");
            }

            // If login fails
            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == model.Email);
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

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserEmail");
            Response.Cookies.Delete("UserName");
            // Sign out from authentication
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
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

        [HttpGet]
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

                var user = _context.Users.FirstOrDefault(u => u.Email == email);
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
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                // Create claims
                var claimsIdentity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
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


                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Login");
            }
        }
    }
}
