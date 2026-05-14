using Microsoft.AspNetCore.Mvc;

namespace WebSegundocorte.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
