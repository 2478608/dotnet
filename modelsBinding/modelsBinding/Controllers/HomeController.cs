using Microsoft.AspNetCore.Mvc;
using modelsBinding.Models;

namespace modelsBinding.Controllers
{
    public class HomeController : Controller
    {
        [Route("register")]
        public IActionResult Index(Person person)
        {
            if (!ModelState.IsValid)
            {
                string err = string.Join("\n",
                    ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                );

                return BadRequest(err);
            }

            return Content($"{person}");
        }
    }
}