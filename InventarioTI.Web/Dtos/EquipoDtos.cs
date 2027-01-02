using System.ComponentModel.DataAnnotations;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Dtos;

// Lo que la API DEVUELVE
public record EquipoDto(
    int Id,
    string CodigoInterno,
    TipoEquipo Tipo,
    string Marca,
    string Modelo,
    string Serial,
    DateTime? FechaCompra,
    EstadoEquipo Estado,
    string? Observaciones,
    Guid CodigoPublico);

// Lo que la API RECIBE al crear o editar (sin Estado ni CodigoPublico)
public class EquipoGuardarDto
{
    [Required(ErrorMessage = "El código interno es obligatorio")]
    [StringLength(20)]
    public string CodigoInterno { get; set; } = string.Empty;

    public TipoEquipo Tipo { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria")]
    [StringLength(50)]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio")]
    [StringLength(50)]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El serial es obligatorio")]
    [StringLength(50)]
    public string Serial { get; set; } = string.Empty;

    public DateTime? FechaCompra { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }
}

// Lo que la API RECIBE para cambiar solo el estado
public class CambiarEstadoDto
{
    [Required(ErrorMessage = "El estado es obligatorio")]
    public EstadoEquipo? Estado { get; set; }
}