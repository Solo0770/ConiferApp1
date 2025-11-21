using Microsoft.AspNetCore.Mvc;

namespace ConiferApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}


