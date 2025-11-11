using Microsoft.AspNetCore.Mvc;

namespace FrontProject_mvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
