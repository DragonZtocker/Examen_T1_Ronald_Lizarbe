using Microsoft.EntityFrameworkCore;
using T1_Lizarbe_Ronald.Models;

namespace T1_Lizarbe_Ronald.Data
{
    // 3.4 Capa de datos: contexto de Entity Framework Core que mapea
    // la entidad Distribuidor contra la base de datos SQL Server.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Distribuidor> Distribuidores { get; set; }
    }
}
