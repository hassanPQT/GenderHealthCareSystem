using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PRN222_Final.Models;
using System;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace PRN222_Final.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If user is already logged in, redirect to home
            if (HttpContext.Session.GetString("UserEmail") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Get credentials from appsettings.json
            var appEmail = _configuration["Account:AppEmail"];
            var appPassword = _configuration["Account:AppPassword"];

            // Validate credentials
            if (model.Email == appEmail && model.Password == appPassword)
            {
                // Set session
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserName", model.Email.Split('@')[0]); // Get username from email

                // If remember me is checked, set cookie
                if (model.RememberMe)
                {
                    var cookieOptions = new CookieOptions
                    {
                        Expires = DateTime.Now.AddDays(30),
                        HttpOnly = true
                    };
                    Response.Cookies.Append("UserEmail", model.Email, cookieOptions);
                }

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

        public IActionResult Logout()
        {
            // Clear session
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserEmail");

            return RedirectToAction("Login");
        }
    }
}
