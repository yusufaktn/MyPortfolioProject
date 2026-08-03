using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Portfolio_MYA.Data;
using Portfolio_MYA.Data.Context;

namespace Portfolio_MYA.Controllers
{
    public class ProjectController : Controller
    {

        private readonly AppDbContext _context;

        public ProjectController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            var projects = _context.Projects.ToList();
            return View(projects);
        }

        [HttpGet]
        public IActionResult CreateProject()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateProject(Project project)
        {
            if (!ModelState.IsValid)
            {
                return View(project);
            }
            _context.Add(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
            
        }

        [HttpGet]
        public IActionResult UpdateProject(int id)
        {
            var entitiy = _context.Projects.Find(id);
            return View(entitiy);
        }

        [HttpPost]
        public IActionResult UpdateProject(Project project)
        {
            if (!ModelState.IsValid)
            {
                return View(project);
            }
            _context.Update(project);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteProject(int id)
        {
            var entity = _context.Projects.Find(id);
            _context.Projects.Remove(entity);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
