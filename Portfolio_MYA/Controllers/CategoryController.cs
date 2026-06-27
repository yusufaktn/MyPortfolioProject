using Microsoft.AspNetCore.Mvc;

namespace Portfolio_MYA.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
