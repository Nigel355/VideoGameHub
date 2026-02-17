using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VideoGameHub.Data;
using VideoGameHub.Models;

namespace VideoGameHub.Controllers
{
    public class VideojuegosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VideojuegosController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Index()
        {
            var lista = _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Comentarios) 
                .ToList();

            return View(lista);
        }

        
        public IActionResult Details(int id)
        {
            var juego = _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .Include(v => v.Comentarios)
                .FirstOrDefault(v => v.Id == id);

            if (juego == null)
                return NotFound();

            return View(juego);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Generos = new SelectList(_context.Generos, "Id", "Nombre");
            ViewBag.Plataformas = new SelectList(_context.Plataformas, "Id", "Nombre");

            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(Videojuego videojuego, IFormFile imagenArchivo)
        {
            if (imagenArchivo != null)
            {
                using (var ms = new MemoryStream())
                {
                    await imagenArchivo.CopyToAsync(ms);
                    videojuego.Imagen = ms.ToArray();
                }
            }

            _context.Videojuegos.Add(videojuego);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

       
        public IActionResult Edit(int id)
        {
            var juego = _context.Videojuegos.Find(id);

            ViewBag.Generos = new SelectList(_context.Generos, "Id", "Nombre", juego.GeneroId);
            ViewBag.Plataformas = new SelectList(_context.Plataformas, "Id", "Nombre", juego.PlataformaId);

            return View(juego);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, Videojuego videojuego, IFormFile imagenArchivo)
        {
            if (id != videojuego.Id)
                return NotFound();

            var juegoDb = await _context.Videojuegos.FindAsync(id);

            if (juegoDb == null)
                return NotFound();

            juegoDb.Titulo = videojuego.Titulo;
            juegoDb.Precio = videojuego.Precio;
            juegoDb.GeneroId = videojuego.GeneroId;
            juegoDb.PlataformaId = videojuego.PlataformaId;

            if (imagenArchivo != null)
            {
                using (var ms = new MemoryStream())
                {
                    await imagenArchivo.CopyToAsync(ms);
                    juegoDb.Imagen = ms.ToArray();
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var juego = _context.Videojuegos
                .Include(v => v.Genero)
                .Include(v => v.Plataforma)
                .FirstOrDefault(v => v.Id == id);

            return View(juego);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var juego = _context.Videojuegos.Find(id);
            _context.Videojuegos.Remove(juego);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        
        public FileResult ObtenerImagen(int id)
        {
            var juego = _context.Videojuegos.Find(id);

            if (juego?.Imagen != null)
                return File(juego.Imagen, "image/jpeg");

            return null;
        }
    }
}