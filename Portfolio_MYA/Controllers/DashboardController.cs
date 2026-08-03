using Microsoft.AspNetCore.Mvc;

namespace Portfolio_MYA.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {

            return View();
        }
    }
}
