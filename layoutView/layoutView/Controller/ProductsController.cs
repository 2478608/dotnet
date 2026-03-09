using Microsoft.AspNetCore.Mvc;

namespace layoutView.Controller
{
    public class ProductsController : ControllerBase
    {
        [Route("products")]
        public IActionResult Index()
        {
            return View();
        }
         

        [Route("search-products")]
        public IActionResult Search()
        {
            return View();
        }

        [Route("order-products")]
        public IActionResult Order()
        {
            return View();
        }
    }
}
