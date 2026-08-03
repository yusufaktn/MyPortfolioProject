using Microsoft.AspNetCore.Mvc;

namespace Portfolio_MYA.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Layout()
        {
            return View();
        }

        public PartialViewResult Head()
        {
            return PartialView();
        }
    }
}
