using System.ComponentModel.DataAnnotations;

namespace InventarioTI.Web.Models;

public enum EstadoEquipo
{
    Disponible,
    Asignado,
    [Display(Name = "En reparación")]
    EnReparacion,
    [Display(Name = "Dado de baja")]
    DadoDeBaja
}