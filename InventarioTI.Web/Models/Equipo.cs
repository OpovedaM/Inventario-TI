using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Models;

public class Equipo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código interno es obligatorio")]
    [StringLength(20)]
    [Display(Name = "Código interno")]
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

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de compra")]
    public DateTime? FechaCompra { get; set; }

    public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;

    [StringLength(500)]
    public string? Observaciones { get; set; }

    public Guid CodigoPublico { get; set; } = Guid.NewGuid();
}