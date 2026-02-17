using System.ComponentModel.DataAnnotations;

namespace VideoGameHub.Models
{
    public class Comentario
    {
        public int Id { get; set; }

        [Required]
        public string TextoComentario { get; set; }

        [Range(1, 5)]
        public int Valoracion { get; set; }

        public DateTime Fecha { get; set; }

        public int VideojuegoId { get; set; }

        public Videojuego Videojuego { get; set; }
    }
}