using Microsoft.AspNetCore.Mvc;
using IActionResultExample.Models;

namespace IActionResultExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("bookstore/{bookid?}/{isloggedin?}")]
        public IActionResult Index(int? bookid, [FromRoute] bool? isloggedin, Book book)
        {
            // Book id can't be empty
            if (bookid.HasValue == false)
            {
                return BadRequest("Book id is not supplied or empty");
            }

            if (bookid <= 0)
            {
                return BadRequest("Book id can't be less than or equal to zero");
            }

            if (bookid > 1000)
            {
                return NotFound("Book id can't be greater than 1000");
            }

            // isloggedin should be true
            if (isloggedin == false)
            {
                // return Unauthorized("User must be logged in to access this resource");
                return StatusCode(401, "User must be logged in to access this resource");
            }

            return Content($"Book Id: {bookid}, Book: {book}", "text/plain");
        }
    }
}