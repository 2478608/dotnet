using Microsoft.AspNetCore.Mvc;

namespace controlller.Controllers
{
    public class HomeController : Controller
    {
        [Route("hello")]
        public string Hello()
        {
            return "hello from masoom";
        }

        [Route("hello/{id:int}")]
        public string Hello2(int id)
        {
            return $"id if {id}";
        }

        [Route("contact-us/{mobile:regex(^\\d{{10}}$)}")]
            public string Contact(string mobile)
        {
            return $"Hello contact : {mobile}";
        }
        }
    
}
