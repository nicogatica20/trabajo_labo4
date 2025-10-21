using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using practica_final.Models;

namespace practica_final.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Ticket>Tickets { get; set; }
    public DbSet<Estado> Estados { get; set; }
    public DbSet<TicketDetalle> TicketDetalles { get; set; }
    public DbSet<Afiliado> Afiliados { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Estado>().HasData(
            new Estado { Id = 1, Descripcion = "Pendiente" },
            new Estado { Id = 2, Descripcion = "En Proceso" },
            new Estado { Id = 3, Descripcion = "Resuelto" }
        );
    }
}
