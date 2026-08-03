using Microsoft.AspNetCore.Mvc;

namespace Portfolio_MYA.Controllers
{
    public class BannerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
