using AmbiensaProyectos.Components;
using AmbiensaProyectos.Data;
using AmbiensaProyectos.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// UI (Blazor Server) y backend (EF Core) viven en este mismo proyecto.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var cadena = builder.Configuration.GetConnectionString("DefaultConnection")
             ?? "Data Source=ambiensa.db";

builder.Services.AddDbContextFactory<AppDbContext>(opciones =>
    opciones.UseSqlite(cadena)
            // Muestra en la consola el SQL que EF Core genera (útil para las capturas).
            .LogTo(Console.WriteLine,
                   new[] { RelationalEventId.CommandExecuted },
                   LogLevel.Information));

builder.Services.AddScoped<ProyectoService>();

var app = builder.Build();

// Crea la base de datos SQLite y la tabla si no existen.
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    using var db = factory.CreateDbContext();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
