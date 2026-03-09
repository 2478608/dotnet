using Microsoft.AspNetCore.Mvc;

namespace controlller.Controllers
{
    public class jsonResult : Controller
    {
        [Route("json/simple")]
        public JsonResult Simple()
        {
            return new JsonResult(new
            {
                message = "Hello from JSON",
                author = "Masoom"
            });
        }

        [Route("json/student")]
        public JsonResult Student()
        {
            var student = new
            {
                Id = 1,
                Name = "Masoom Raza"
            };

            return new JsonResult(student);
        }

        [Route("json/students")]
        public JsonResult Students()
        {
            var list = new[]
            {
                new { Id = 1, Name = "Masoom" },
                new { Id = 2, Name = "Raza" },
                new { Id = 3, Name = "John" }
            };

            return new JsonResult(list);
        }

        [Route("json/dictionary")]
        public JsonResult DictionaryData()
        {
            var dict = new Dictionary<string, string>()
            {
                { "name", "Masoom" },
                { "role", "Developer" }
            };

            return new JsonResult(dict);
        }

        [Route("json/details/{id:int}")]
        public JsonResult Details(int id)
        {
            return new JsonResult(new
            {
                message = "Student detail",
                studentId = id
            });
        }
    }
}