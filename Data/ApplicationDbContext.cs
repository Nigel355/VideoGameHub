using Microsoft.EntityFrameworkCore;
using VideoGameHub.Models;

namespace VideoGameHub.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Plataforma> Plataformas { get; set; }
        public DbSet<Videojuego> Videojuegos { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Genero> Generos { get; set; }
    }
}