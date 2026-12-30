using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Models;

public class Empleado
{
    public int Id { get; set; }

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
[Required(ErrorMessage = "El área es obligatoria")]
    [Display(Name = "Área")]
    public int AreaId { get; set; }
    [Display(Name = "Área")]
    public Area? Area { get; set; }

}