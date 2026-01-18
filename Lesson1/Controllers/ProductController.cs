using Microsoft.AspNetCore.Mvc;

namespace Lesson1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Product()
        {
            return View();
        }
    }
}
