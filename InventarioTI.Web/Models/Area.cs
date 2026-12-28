using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Models;

public class Area
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    public List<Empleado> Empleados { get; set; } = new();
}