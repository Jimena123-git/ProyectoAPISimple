using Microsoft.EntityFrameworkCore;
using Parcial2DDA.Models;

namespace Parcial2DDA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Lectura> Lecturas { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<CompraCompletada> ComprasCompletadas { get; set; }
    }
}
