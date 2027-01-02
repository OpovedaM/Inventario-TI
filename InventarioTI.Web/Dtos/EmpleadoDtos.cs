using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Dtos;

// Lo que la API DEVUELVE
public record EmpleadoDto(
    int Id,
    string Nombres,
    string Apellidos,
    string Documento,
    string? Correo,
    string? Cargo,
    bool Activo,
    int AreaId,
    string AreaNombre);

// Lo que la API RECIBE al crear o editar
public class EmpleadoGuardarDto
{
    [Required(ErrorMessage = "Los nombres son obligatorios")]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio")]
    [StringLength(20)]
    public string Documento { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [StringLength(150)]
    public string? Correo { get; set; }

    [StringLength(100)]
    public string? Cargo { get; set; }

    public bool Activo { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un área válida")]
    public int AreaId { get; set; }
}