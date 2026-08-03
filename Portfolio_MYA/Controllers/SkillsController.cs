using Microsoft.AspNetCore.Mvc;

namespace Portfolio_MYA.Controllers
{
    public class SkillsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
