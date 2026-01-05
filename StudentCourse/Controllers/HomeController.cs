using Microsoft.AspNetCore.Mvc;

namespace StudentCourse.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
