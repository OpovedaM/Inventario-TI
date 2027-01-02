using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Dtos;

// Lo que la API DEVUELVE
public record AreaDto(int Id, string Nombre, string? Descripcion, int CantidadEmpleados);

// Lo que la API RECIBE al crear o editar
public class AreaGuardarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descripcion { get; set; }
}