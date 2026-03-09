using Microsoft.AspNetCore.Mvc;
using Services;
using ServiceContracts;

namespace dependenctInjection.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICitiesServices _citiesServices;

        public HomeController()
        {
            //_cityService = new CitiesService();
            _citiesServices = null;
        }

        [Route("/")]
        public IActionResult Index()
        {
            List<string> city = _citiesServices.GetCities();
            return View(city);
        }
    }
}
