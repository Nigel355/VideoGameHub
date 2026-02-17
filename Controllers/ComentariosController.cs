using Microsoft.AspNetCore.Mvc;
using VideoGameHub.Data;
using VideoGameHub.Models;

namespace VideoGameHub.Controllers
{
    public class ComentariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComentariosController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AgregarComentario(Comentario comentario)
        {
           
            if (comentario.Valoracion < 1 || comentario.Valoracion > 5)
            {
                return BadRequest("La valoración debe estar entre 1 y 5.");
            }

            
            var juegoExiste = _context.Videojuegos.Any(v => v.Id == comentario.VideojuegoId);

            if (!juegoExiste)
            {
                return NotFound();
            }

            comentario.Fecha = DateTime.Now;

            _context.Comentarios.Add(comentario);
            _context.SaveChanges();

            TempData["Mensaje"] = "Comentario agregado correctamente.";

            return RedirectToAction("Details", "Videojuegos",
                new { id = comentario.VideojuegoId });
        }
    }
}
