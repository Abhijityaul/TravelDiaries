using Microsoft.AspNetCore.Mvc;
using TravelDiaries.Services.Interfaces;
using TravelDiaries.ViewModels;

namespace TravelDiaries.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICountryService _countryService;

        public HomeController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new MapViewModel());
        }


        [HttpPost]
        public IActionResult AddCountry(MapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var country = _countryService.FindCountryByName(model.CountryName);

            if (country == null)
            {
                ModelState.AddModelError("CountryName", "Country not found.");
                return View("Index", model);
            }

            // We'll continue here in the next step

            return View("Index", model);
        }
    }
}