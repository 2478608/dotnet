using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace controlller.Controllers
{
    public class allInOne : Controller
    {

         [HttpGet("index")]
        public IActionResult Index()
        {
            return Content("Welcome to Sample Controller!", "text/plain");
        }

         [HttpGet("getjson")]
        public IActionResult GetJson()
        {
            var data = new
            {
                Id = 1,
                Name = "Masoom",
                Role = "Developer"
            };

            return Json(data);
        }

         [HttpGet("download")]
        public IActionResult Download()
        {
            var fileBytes = Encoding.UTF8.GetBytes("This is sample file content.");
            var fileName = "sample.txt";

            return File(fileBytes, "text/plain", fileName);
        }

         [HttpGet("notfound")]
        public IActionResult NotFoundResult()
        {
            return StatusCode(StatusCodes.Status404NotFound, "Item not found");
        }

         [HttpGet("go-home")]
        public IActionResult RedirectToHome()
        {
            return RedirectToAction("Index");
        }

         [HttpGet("hello/{name}")]
        public IActionResult Hello(string name)
        {
            return Content($"Hello, {name}!");
        }





    }
}
