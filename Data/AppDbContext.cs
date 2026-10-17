using AmbiensaProyectos.Models;
using Microsoft.EntityFrameworkCore;

namespace AmbiensaProyectos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ProyectoVivienda> Proyectos => Set<ProyectoVivienda>();
}
