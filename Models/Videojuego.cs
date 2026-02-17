using System.ComponentModel.DataAnnotations;

namespace VideoGameHub.Models
{
    public class Videojuego
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        public int GeneroId { get; set; }
        public Genero Genero { get; set; }

        public int PlataformaId { get; set; }
        public Plataforma Plataforma { get; set; }

        public decimal Precio { get; set; }

        public byte[] Imagen { get; set; }

        public List<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}