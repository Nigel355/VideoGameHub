using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameHub.Data;
using VideoGameHub.Models;

namespace VideoGameHub.Controllers
{
    [Route("Generos")]
    public class GenerosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GenerosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Generos
        [HttpGet("")]
        public ActionResult Index()
        {
            var generos = _context.Generos.ToList();
            return View(generos);
        }

        // GET: Generos/Create
        [HttpGet("Create")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Generos/Create
        [HttpPost("Create")]
        public ActionResult Create(Genero genero)
        {
            if (ModelState.IsValid)
            {
                _context.Generos.Add(genero);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(genero);
        }

        // GET: Generos/Edit/5
        [HttpGet("Edit/{id}")]
        public ActionResult Edit(int id)
        {
            var genero = _context.Generos.Find(id);
            if (genero == null)
                return NotFound();

            return View(genero);
        }

        // POST: Generos/Edit
        [HttpPost("Edit")]
        public ActionResult Edit(Genero genero)
        {
            if (ModelState.IsValid)
            {
                _context.Generos.Update(genero);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(genero);
        }

        // GET: Generos/Delete/5
        [HttpGet("Delete/{id}")]
        public ActionResult Delete(int id)
        {
            var genero = _context.Generos.Find(id);
            if (genero == null)
                return NotFound();

            _context.Generos.Remove(genero);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Ejemplo ContentResult
        [HttpGet("Info")]
        public ContentResult Info()
        {
            return Content("Controlador de Géneros funcionando correctamente");
        }
    }
}