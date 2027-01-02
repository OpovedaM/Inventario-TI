using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioTI.Web.Data;
using InventarioTI.Web.Dtos;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Controllers.Api;

[ApiController]
[Route("api/areas")]
public class AreasApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AreasApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/areas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AreaDto>>> GetAll()
    {
        return await _context.Areas
            .OrderBy(a => a.Nombre)
            .Select(a => new AreaDto(a.Id, a.Nombre, a.Descripcion, a.Empleados.Count))
            .ToListAsync();
    }

    // GET: api/areas/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AreaDto>> GetById(int id)
    {
        var area = await _context.Areas
            .Where(a => a.Id == id)
            .Select(a => new AreaDto(a.Id, a.Nombre, a.Descripcion, a.Empleados.Count))
            .FirstOrDefaultAsync();

        if (area == null)
        {
            return NotFound();
        }
        return area;
    }

    // POST: api/areas
    [HttpPost]
    public async Task<ActionResult<AreaDto>> Create(AreaGuardarDto dto)
    {
        string nombre = dto.Nombre.Trim();

        if (await NombreRepetidoAsync(nombre, 0))
        {
            return Conflict(new { mensaje = "Ya existe un área con ese nombre." });
        }

        var area = new Area { Nombre = nombre, Descripcion = dto.Descripcion };
        _context.Areas.Add(area);
        await _context.SaveChangesAsync();

        var resultado = new AreaDto(area.Id, area.Nombre, area.Descripcion, 0);
        return CreatedAtAction(nameof(GetById), new { id = area.Id }, resultado);
    }

    // PUT: api/areas/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AreaGuardarDto dto)
    {
        var area = await _context.Areas.FindAsync(id);
        if (area == null)
        {
            return NotFound();
        }

        string nombre = dto.Nombre.Trim();
        if (await NombreRepetidoAsync(nombre, id))
        {
            return Conflict(new { mensaje = "Ya existe un área con ese nombre." });
        }

        area.Nombre = nombre;
        area.Descripcion = dto.Descripcion;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/areas/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var area = await _context.Areas.FindAsync(id);
        if (area == null)
        {
            return NotFound();
        }

        if (await _context.Empleados.AnyAsync(e => e.AreaId == id))
        {
            return Conflict(new { mensaje = "No se puede borrar el área porque tiene empleados." });
        }

        _context.Areas.Remove(area);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> NombreRepetidoAsync(string nombre, int idExcluir)
    {
        string nombreMinusculas = nombre.ToLower();
        return _context.Areas.AnyAsync(a => a.Id != idExcluir && a.Nombre.ToLower() == nombreMinusculas);
    }
}