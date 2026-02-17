using Microsoft.AspNetCore.Mvc;
using VideoGameHub.Data;
using VideoGameHub.Models;

namespace VideoGameHub.Controllers
{
    [Route("Plataformas")]
    public class PlataformasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlataformasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View(_context.Plataformas.ToList());
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("Create")]
        public IActionResult Create(Plataforma plataforma)
        {
            if (ModelState.IsValid)
            {
                _context.Plataformas.Add(plataforma);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(plataforma);
        }

        [HttpGet("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var plataforma = _context.Plataformas.Find(id);
            if (plataforma == null)
                return NotFound();

            _context.Plataformas.Remove(plataforma);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}