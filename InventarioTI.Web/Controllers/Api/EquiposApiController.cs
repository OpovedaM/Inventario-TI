using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioTI.Web.Data;
using InventarioTI.Web.Dtos;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Controllers.Api;

[ApiController]
[Route("api/equipos")]
public class EquiposApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EquiposApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/equipos?estado=Disponible&tipo=Portatil
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipoDto>>> GetAll(
        [FromQuery] EstadoEquipo? estado, [FromQuery] TipoEquipo? tipo)
    {
        var consulta = _context.Equipos.AsQueryable();

        if (estado.HasValue)
        {
            consulta = consulta.Where(e => e.Estado == estado.Value);
        }
        if (tipo.HasValue)
        {
            consulta = consulta.Where(e => e.Tipo == tipo.Value);
        }

        return await consulta
            .OrderBy(e => e.CodigoInterno)
            .Select(e => ADto(e))
            .ToListAsync();
    }

    // GET: api/equipos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EquipoDto>> GetById(int id)
    {
        var equipo = await _context.Equipos.FindAsync(id);
        if (equipo == null)
        {
            return NotFound();
        }
        return ADto(equipo);
    }

    // GET: api/equipos/qr/3f2a9c1e-...  -> lo que usará la app al escanear el QR
    [HttpGet("qr/{codigoPublico:guid}")]
    public async Task<ActionResult<EquipoDto>> GetByCodigoPublico(Guid codigoPublico)
    {
        var equipo = await _context.Equipos.FirstOrDefaultAsync(e => e.CodigoPublico == codigoPublico);
        if (equipo == null)
        {
            return NotFound();
        }
        return ADto(equipo);
    }

    // POST: api/equipos
    [HttpPost]
    public async Task<ActionResult<EquipoDto>> Create(EquipoGuardarDto dto)
    {
        string codigo = dto.CodigoInterno.Trim().ToUpper();
        string serial = dto.Serial.Trim().ToUpper();

        string? error = await ValidarUnicosAsync(codigo, serial, 0);
        if (error != null)
        {
            return Conflict(new { mensaje = error });
        }

        var equipo = new Equipo
        {
            CodigoInterno = codigo,
            Tipo = dto.Tipo,
            Marca = dto.Marca.Trim(),
            Modelo = dto.Modelo.Trim(),
            Serial = serial,
            FechaCompra = dto.FechaCompra,
            Observaciones = dto.Observaciones
        };
        _context.Equipos.Add(equipo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = equipo.Id }, ADto(equipo));
    }

    // PUT: api/equipos/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EquipoGuardarDto dto)
    {
        var equipo = await _context.Equipos.FindAsync(id);
        if (equipo == null)
        {
            return NotFound();
        }

        string codigo = dto.CodigoInterno.Trim().ToUpper();
        string serial = dto.Serial.Trim().ToUpper();

        string? error = await ValidarUnicosAsync(codigo, serial, id);
        if (error != null)
        {
            return Conflict(new { mensaje = error });
        }

        equipo.CodigoInterno = codigo;
        equipo.Tipo = dto.Tipo;
        equipo.Marca = dto.Marca.Trim();
        equipo.Modelo = dto.Modelo.Trim();
        equipo.Serial = serial;
        equipo.FechaCompra = dto.FechaCompra;
        equipo.Observaciones = dto.Observaciones;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PATCH: api/equipos/5/estado  -> cambia solo el estado
    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, CambiarEstadoDto dto)
    {
        var equipo = await _context.Equipos.FindAsync(id);
        if (equipo == null)
        {
            return NotFound();
        }

        if (dto.Estado == EstadoEquipo.Asignado && equipo.Estado != EstadoEquipo.Asignado)
        {
            return BadRequest(new { mensaje = "El estado Asignado se pone automáticamente al asignar el equipo a un empleado." });
        }

        equipo.Estado = dto.Estado!.Value;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/equipos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var equipo = await _context.Equipos.FindAsync(id);
        if (equipo == null)
        {
            return NotFound();
        }

        _context.Equipos.Remove(equipo);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Devuelve el mensaje de error, o null si el código y el serial están libres
    private async Task<string?> ValidarUnicosAsync(string codigo, string serial, int idExcluir)
    {
        if (await _context.Equipos.AnyAsync(e => e.Id != idExcluir && e.CodigoInterno == codigo))
        {
            return "Ya existe un equipo con ese código interno.";
        }
        if (await _context.Equipos.AnyAsync(e => e.Id != idExcluir && e.Serial == serial))
        {
            return "Ya existe un equipo con ese serial.";
        }
        return null;
    }

    // Convierte una entidad Equipo en su DTO
    private static EquipoDto ADto(Equipo e) => new(
        e.Id, e.CodigoInterno, e.Tipo, e.Marca, e.Modelo, e.Serial,
        e.FechaCompra, e.Estado, e.Observaciones, e.CodigoPublico);
}