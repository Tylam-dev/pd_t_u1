using AmbiensaProyectos.Data;
using AmbiensaProyectos.Models;
using Microsoft.EntityFrameworkCore;

namespace AmbiensaProyectos.Services;

/// <summary>Backend: operaciones CRUD con Entity Framework Core (sin escribir SQL).</summary>
public class ProyectoService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ProyectoService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    // CREATE: Add + SaveChanges genera el INSERT
    public async Task CrearAsync(ProyectoVivienda proyecto)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Proyectos.Add(proyecto);
        await db.SaveChangesAsync();
    }

    // READ: LINQ -> SELECT
    public async Task<List<ProyectoVivienda>> ListarAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Proyectos.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
    }

    // UPDATE: se modifica el objeto rastreado y SaveChanges genera el UPDATE
    public async Task ActualizarAsync(ProyectoVivienda datos)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var proyecto = await db.Proyectos.FindAsync(datos.Id);
        if (proyecto is null) return;

        proyecto.Nombre = datos.Nombre;
        proyecto.Ubicacion = datos.Ubicacion;
        proyecto.FechaAperturaVentas = datos.FechaAperturaVentas;
        proyecto.VillasDisponibles = datos.VillasDisponibles;
        await db.SaveChangesAsync();
    }

    // DELETE: Remove + SaveChanges genera el DELETE
    public async Task EliminarAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var proyecto = await db.Proyectos.FindAsync(id);
        if (proyecto is null) return;

        db.Proyectos.Remove(proyecto);
        await db.SaveChangesAsync();
    }
}
