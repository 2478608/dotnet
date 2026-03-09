//using Microsoft.AspNetCore.Mvc;
//using modelsBinding.Models;

//namespace modelsBinding.Controllers
//{
//    public class BookStoreController : Controller
//    {
//        public IActionResult Index(Book book)
//        {
             
//            return Content($"Index → BookId: {book.BookId}, LoggedIn: {book.IsLoggIn}");
//        }

//        public IActionResult Details([FromRoute] int? bookId, [FromQuery] string? category)
//        {
//            return Content($"Details → BookId: {bookId}, Category: {category}");
//        }

//        public IActionResult Filter(Book model)
//        {
//            return Content($"Filter → {model.BookId} {model.IsLoggIn} {model.SortBy}");
//        }

//        public IActionResult Search([FromQuery] string keyword, [FromQuery] int page = 1)
//        {
//            return Content($"Search → '{keyword}', Page: {page}");
//        }

//        [HttpGet("bookstore/status/{bookId?}")]
//        public IActionResult Status(int? bookId)
//        {
//            return Content($"Status → {bookId}");
//        }
//    }


//}
