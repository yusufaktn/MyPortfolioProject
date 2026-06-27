using Microsoft.AspNetCore.Mvc;
using Portfolio_MYA.Data;
using Portfolio_MYA.Data.Context;

namespace Portfolio_MYA.Controllers
{
    public class AboutController : Controller
    { 
        private readonly AppDbContext _context;

        public AboutController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var about = _context.Abouts.FirstOrDefault();
            return View(about);
        }
    }
}
