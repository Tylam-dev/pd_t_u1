using System.ComponentModel.DataAnnotations;

namespace AmbiensaProyectos.Models;

/// <summary>Entidad: cada objeto se mapea a una fila de la tabla Proyectos.</summary>
public class ProyectoVivienda
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(150)]
    public string Ubicacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de apertura de ventas es obligatoria.")]
    public DateOnly FechaAperturaVentas { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(0, 10000, ErrorMessage = "Las villas disponibles deben ser 0 o más.")]
    public int VillasDisponibles { get; set; }
}
