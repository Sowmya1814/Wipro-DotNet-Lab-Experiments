using Microsoft.AspNetCore.Mvc;
using Experiment05_AjaxMVC.Data;

namespace Experiment05_AjaxMVC.Controllers
{
    public class LocationController : Controller
    {
        public IActionResult Index()
        {
            return View(SampleData.Countries);
        }

        [HttpGet]
        public IActionResult GetStates(int countryId)
        {
            var states = SampleData.States
                .Where(s => s.CountryId == countryId)
                .Select(s => new
                {
                    id = s.StateId,
                    name = s.Name
                })
                .ToList();

            return Json(states);
        }

        [HttpGet]
        public IActionResult GetCities(int stateId)
        {
            var cities = SampleData.Cities
                .Where(c => c.StateId == stateId)
                .Select(c => new
                {
                    id = c.CityId,
                    name = c.Name
                })
                .ToList();

            return Json(cities);
        }

        [HttpGet]
        public IActionResult LocationResult(
            int countryId, int stateId, int cityId)
        {
            var country = SampleData.Countries
                .FirstOrDefault(c => c.CountryId == countryId);

            var state = SampleData.States
                .FirstOrDefault(s => s.StateId == stateId
                    && s.CountryId == countryId);

            var city = SampleData.Cities
                .FirstOrDefault(c => c.CityId == cityId
                    && c.StateId == stateId);

            if (country == null || state == null || city == null)
            {
                return BadRequest("Invalid location selection.");
            }

            string location = $"{city.Name}, {state.Name}, {country.Name}";

            return PartialView("_LocationResult", location);
        }
    }

    
}