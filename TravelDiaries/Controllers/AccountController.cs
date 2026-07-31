using Microsoft.AspNetCore.Mvc;
using TravelDiaries.Models;
using TravelDiaries.Services.Interfaces;
using TravelDiaries.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace TravelDiaries.Controllers
{
    public class AccountController : Controller 
    {
        private readonly IUserService _userService;

        public AccountController(IUserService service)
        {
            _userService = service;
        }

        [HttpGet]
        public ActionResult Register()
        {
            Console.WriteLine("Inside Register get");
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            Console.WriteLine("Inside Register post");
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            User user = new User
            {
                Name = model.Name,
                Email = model.Email,
                //not hashed yet
                PasswordHash = model.Password
            };
           
            string result = _userService.Register(user);

            if (result == "SUCCESS")
                return RedirectToAction("Login");

            ModelState.AddModelError("", result);
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LoginAsync(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            User? user = _userService.Login(model);
            if (user == null)
            {
                ModelState.AddModelError("","Invalide Email or Password");
                return View(model);
            }
            var claims = new List<Claim>{
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
                };

            // Create Identity
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Create Principal
            var principal = new ClaimsPrincipal(identity);

            // Sign In (Creates Authentication Cookie)
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home");
           
        }

        public async Task<IActionResult> LogOutAsync()
        {
            await HttpContext.SignOutAsync(
       CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}
