using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace controlller.Controllers
{
    public class oneController : Controller
    {
        [Route("basic/content")]
        public IActionResult GetContent()
        {
            return Content("hello");
        }

        [Route("basic/json")]
        public IActionResult getJson()
        {
            var data = new
            {
                id = 1,
                name = "masoom",
                message = "this is json ex"
            };
            return Json(data);
        }

        [Route("basic/file")]
        public IActionResult GetFile()
        {
            string content = "this is simple file";
            byte[] bytes= Encoding.UTF8.GetBytes(content);
            return File(bytes, "text/plain", "sample.txt");
        }

    }
}
