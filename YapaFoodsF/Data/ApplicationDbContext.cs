using Microsoft.EntityFrameworkCore;
using YapaFoodsF.Models;


namespace YapaFoodsF.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Local> Locales { get; set; } = null!;

        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Oferta> Ofertas { get; set; } = null!;
    }
}