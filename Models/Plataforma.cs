using System.ComponentModel.DataAnnotations;

namespace VideoGameHub.Models
{
    public class Plataforma
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public List<Videojuego> Videojuegos { get; set; }
    }
}