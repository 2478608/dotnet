using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace controlller.Controllers
{
    public class fileController : Controller
    {
        [Route("file/text")]
        public FileResult getFile()
        {
            var cont = "this is file";
            var bytes = Encoding.UTF8.GetBytes(cont);
            return File(bytes, "text/plain", "sample.txt");
        }


        [Route("file/image")]
        public FileResult GetImage()
        {
            string content = "Hello Masoom! This is your first FileResult example.";

            byte[] bytes = Encoding.UTF8.GetBytes(content);


            return File(bytes, "image/png", "picture.png");
        }

    }
}
