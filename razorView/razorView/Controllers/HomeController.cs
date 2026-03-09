using Microsoft.AspNetCore.Mvc;

namespace razorView.Controllers
{
    public class HomeController : Controller
    {
        [Route("home")]
        public IActionResult Index()
        { 
            return View(); //Views/Home/Index.cshtml
            //retrun View("abc"); //abc.cshtml
            //return new ViewResult() { ViewName = "abc" };
        }
    }
}
