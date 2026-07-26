using Microsoft.AspNetCore.Mvc;
using TravelDiaries.Services.Interfaces;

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

            return View();
        }
    }
}
