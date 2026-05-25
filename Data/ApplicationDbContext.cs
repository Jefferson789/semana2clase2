using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using semana2clase2.Models;

namespace semana2clase2.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<VehiculojeModel> Vehiculos { get; set; }
        public DbSet<Provincia> Provincias { get; set; }
        public DbSet<centrorevision>  CentroRevisiones { get; set; }

    }
}
