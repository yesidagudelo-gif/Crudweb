using Microsoft.EntityFrameworkCore;
using WebSegundocorte.Models;

namespace WebSegundocorte.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Añadimos DbSet para Libros y Libreria
        public DbSet<Libros> Libros => Set<Libros>();
        public DbSet<Libreria> Librerias => Set<Libreria>();
    }
}