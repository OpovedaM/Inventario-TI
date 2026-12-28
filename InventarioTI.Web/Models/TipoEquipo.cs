using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Models;

public enum TipoEquipo
{
    Computador,
    [Display(Name = "Portátil")]
    Portatil,
    Monitor,
    Impresora,
    [Display(Name = "Teléfono")]
    Telefono,
    Otro
}