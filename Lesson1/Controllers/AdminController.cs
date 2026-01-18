using Microsoft.AspNetCore.Mvc;

namespace Lesson1.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult AdminShow()
        {
            return View();
        }
        public IActionResult SignIn()
        {
            return View();
        }

        public IActionResult SignUp()
        {
            return View();
        }
    }
}
