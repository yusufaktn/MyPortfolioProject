using Microsoft.AspNetCore.Mvc;

namespace Portfolio_MYA.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
