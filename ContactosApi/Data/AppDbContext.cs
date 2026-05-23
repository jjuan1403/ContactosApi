using Microsoft.EntityFrameworkCore;
using ContactosApi.Models;

namespace ContactosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Contacto> Contactos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contacto>().ToTable("Contactos");
        }
    }
}
