using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioTI.Web.Data;
using InventarioTI.Web.Dtos;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Controllers.Api;

[ApiController]
[Route("api/empleados")]
public class EmpleadosApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EmpleadosApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/empleados?areaId=2&soloActivos=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmpleadoDto>>> GetAll(
        [FromQuery] int? areaId, [FromQuery] bool soloActivos = false)
    {
        var consulta = _context.Empleados.AsQueryable();

        if (areaId.HasValue)
        {
            consulta = consulta.Where(e => e.AreaId == areaId.Value);
        }
        if (soloActivos)
        {
            consulta = consulta.Where(e => e.Activo);
        }

        return await consulta
            .OrderBy(e => e.Apellidos)
            .Select(e => new EmpleadoDto(e.Id, e.Nombres, e.Apellidos, e.Documento,
                e.Correo, e.Cargo, e.Activo, e.AreaId, e.Area!.Nombre))
            .ToListAsync();
    }

    // GET: api/empleados/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmpleadoDto>> GetById(int id)
    {
        var empleado = await _context.Empleados
            .Where(e => e.Id == id)
            .Select(e => new EmpleadoDto(e.Id, e.Nombres, e.Apellidos, e.Documento,
                e.Correo, e.Cargo, e.Activo, e.AreaId, e.Area!.Nombre))
            .FirstOrDefaultAsync();

        if (empleado == null)
        {
            return NotFound();
        }
        return empleado;
    }

    // POST: api/empleados
    [HttpPost]
    public async Task<ActionResult<EmpleadoDto>> Create(EmpleadoGuardarDto dto)
    {
        var area = await _context.Areas.FindAsync(dto.AreaId);
        if (area == null)
        {
            return BadRequest(new { mensaje = "El área indicada no existe." });
        }

        string documento = dto.Documento.Trim();
        if (await DocumentoRepetidoAsync(documento, 0))
        {
            return Conflict(new { mensaje = "Ya existe un empleado con ese documento." });
        }

        var empleado = new Empleado
        {
            Nombres = dto.Nombres.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Documento = documento,
            Correo = dto.Correo,
            Cargo = dto.Cargo,
            Activo = dto.Activo,
            AreaId = dto.AreaId
        };
        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();

        var resultado = new EmpleadoDto(empleado.Id, empleado.Nombres, empleado.Apellidos,
            empleado.Documento, empleado.Correo, empleado.Cargo, empleado.Activo,
            empleado.AreaId, area.Nombre);
        return CreatedAtAction(nameof(GetById), new { id = empleado.Id }, resultado);
    }

    // PUT: api/empleados/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EmpleadoGuardarDto dto)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }

        if (!await _context.Areas.AnyAsync(a => a.Id == dto.AreaId))
        {
            return BadRequest(new { mensaje = "El área indicada no existe." });
        }

        string documento = dto.Documento.Trim();
        if (await DocumentoRepetidoAsync(documento, id))
        {
            return Conflict(new { mensaje = "Ya existe un empleado con ese documento." });
        }

        empleado.Nombres = dto.Nombres.Trim();
        empleado.Apellidos = dto.Apellidos.Trim();
        empleado.Documento = documento;
        empleado.Correo = dto.Correo;
        empleado.Cargo = dto.Cargo;
        empleado.Activo = dto.Activo;
        empleado.AreaId = dto.AreaId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/empleados/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }

        _context.Empleados.Remove(empleado);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> DocumentoRepetidoAsync(string documento, int idExcluir)
    {
        return _context.Empleados.AnyAsync(e => e.Id != idExcluir && e.Documento == documento);
    }
}