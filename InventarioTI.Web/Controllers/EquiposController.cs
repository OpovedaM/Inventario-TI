using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioTI.Web.Data;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Controllers
{
    public class EquiposController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquiposController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Equipos  -> lista de equipos
        public async Task<IActionResult> Index()
        {
            var equipos = await _context.Equipos
                .OrderBy(e => e.CodigoInterno)
                .ToListAsync();
            return View(equipos);
        }

        // GET: Equipos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipo = await _context.Equipos.FirstOrDefaultAsync(m => m.Id == id);
            if (equipo == null)
            {
                return NotFound();
            }

            return View(equipo);
        }

        // GET: Equipos/Create
        public IActionResult Create()
        {
            return View(new Equipo());
        }

        // POST: Equipos/Create
        // Estado y CodigoPublico NO están en el Bind: siempre toman su valor inicial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CodigoInterno,Tipo,Marca,Modelo,Serial,FechaCompra,Observaciones")] Equipo equipo)
        {
            await ValidarUnicosAsync(equipo);

            if (ModelState.IsValid)
            {
                _context.Add(equipo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(equipo);
        }

        // GET: Equipos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                return NotFound();
            }
            return View(equipo);
        }

        // POST: Equipos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CodigoInterno,Tipo,Marca,Modelo,Serial,FechaCompra,Estado,Observaciones")] Equipo equipo)
        {
            if (id != equipo.Id)
            {
                return NotFound();
            }

            // Se trae el equipo tal como está guardado en la base de datos
            var equipoBd = await _context.Equipos.FindAsync(id);
            if (equipoBd == null)
            {
                return NotFound();
            }

            // "Asignado" solo se pone al asignar el equipo a un empleado (fase 2)
            if (equipo.Estado == EstadoEquipo.Asignado && equipoBd.Estado != EstadoEquipo.Asignado)
            {
                ModelState.AddModelError(nameof(Equipo.Estado),
                    "El estado Asignado se pone automáticamente al asignar el equipo a un empleado.");
            }

            await ValidarUnicosAsync(equipo);

            if (ModelState.IsValid)
            {
                // Se copian SOLO los campos editables. CodigoPublico no se toca.
                equipoBd.CodigoInterno = equipo.CodigoInterno;
                equipoBd.Tipo = equipo.Tipo;
                equipoBd.Marca = equipo.Marca;
                equipoBd.Modelo = equipo.Modelo;
                equipoBd.Serial = equipo.Serial;
                equipoBd.FechaCompra = equipo.FechaCompra;
                equipoBd.Estado = equipo.Estado;
                equipoBd.Observaciones = equipo.Observaciones;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(equipo);
        }

        // GET: Equipos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipo = await _context.Equipos.FirstOrDefaultAsync(m => m.Id == id);
            if (equipo == null)
            {
                return NotFound();
            }

            return View(equipo);
        }

        // POST: Equipos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo != null)
            {
                _context.Equipos.Remove(equipo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Revisa que el código interno y el serial no estén en OTRO equipo
        private async Task ValidarUnicosAsync(Equipo equipo)
        {
            if (!string.IsNullOrWhiteSpace(equipo.CodigoInterno))
            {
                equipo.CodigoInterno = equipo.CodigoInterno.Trim().ToUpper();

                bool codigoRepetido = await _context.Equipos
                    .AnyAsync(e => e.Id != equipo.Id && e.CodigoInterno == equipo.CodigoInterno);

                if (codigoRepetido)
                {
                    ModelState.AddModelError(nameof(Equipo.CodigoInterno), "Ya existe un equipo con ese código interno.");
                }
            }

            if (!string.IsNullOrWhiteSpace(equipo.Serial))
            {
                equipo.Serial = equipo.Serial.Trim().ToUpper();

                bool serialRepetido = await _context.Equipos
                    .AnyAsync(e => e.Id != equipo.Id && e.Serial == equipo.Serial);

                if (serialRepetido)
                {
                    ModelState.AddModelError(nameof(Equipo.Serial), "Ya existe un equipo con ese serial.");
                }
            }
        }
    }
}