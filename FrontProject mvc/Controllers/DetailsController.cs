using Microsoft.AspNetCore.Mvc;

namespace FrontProject_mvc.Controllers
{
    public class DetailsController : Controller
    {
        [Route("details")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
