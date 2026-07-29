using Microsoft.AspNetCore.Mvc;
using TravelDiaries.Models;
using TravelDiaries.Services.Interfaces;
using TravelDiaries.ViewModels;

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
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            User? user = _userService.Login(model);
            if (user == null)
            {
                ModelState.AddModelError("","Invalide Email or Password");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
