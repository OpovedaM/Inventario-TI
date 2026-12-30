using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioTI.Web.Data;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Controllers
{
    public class AreasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AreasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Areas  -> lista de áreas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Areas.ToListAsync());
        }

        // GET: Areas/Details/5  -> detalle de un área
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var area = await _context.Areas.FirstOrDefaultAsync(m => m.Id == id);
            if (area == null)
            {
                return NotFound();
            }

            return View(area);
        }

        // GET: Areas/Create  -> muestra el formulario vacío
        public IActionResult Create()
        {
            return View();
        }

        // POST: Areas/Create  -> recibe el formulario y guarda
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion")] Area area)
        {
            await ValidarNombreUnicoAsync(area);

            if (ModelState.IsValid)
            {
                _context.Add(area);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(area);
        }

        // GET: Areas/Edit/5  -> muestra el formulario con los datos actuales
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var area = await _context.Areas.FindAsync(id);
            if (area == null)
            {
                return NotFound();
            }
            return View(area);
        }

        // POST: Areas/Edit/5  -> recibe el formulario y guarda los cambios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion")] Area area)
        {
            if (id != area.Id)
            {
                return NotFound();
            }

            await ValidarNombreUnicoAsync(area);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(area);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AreaExists(area.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(area);
        }

        // GET: Areas/Delete/5  -> pide confirmación
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var area = await _context.Areas.FirstOrDefaultAsync(m => m.Id == id);
            if (area == null)
            {
                return NotFound();
            }

            return View(area);
        }
                // POST: Areas/Delete/5  -> borra después de confirmar
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var area = await _context.Areas.FindAsync(id);
            if (area == null)
            {
                return RedirectToAction(nameof(Index));
            }

            int cantidadEmpleados = await _context.Empleados.CountAsync(e => e.AreaId == id);
            if (cantidadEmpleados > 0)
            {
                ViewData["Error"] = $"No se puede borrar el área \"{area.Nombre}\" porque tiene {cantidadEmpleados} empleado(s). Primero cámbialos de área.";
                return View("Delete", area);
            }

            _context.Areas.Remove(area);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
       
               private async Task ValidarNombreUnicoAsync(Area area)
        {
            if (string.IsNullOrWhiteSpace(area.Nombre))
            {
                return;
            }

            area.Nombre = area.Nombre.Trim();
            string nombre = area.Nombre.ToLower();

            bool nombreRepetido = await _context.Areas
                .AnyAsync(a => a.Id != area.Id && a.Nombre.ToLower() == nombre);

            if (nombreRepetido)
            {
                ModelState.AddModelError(nameof(Area.Nombre), "Ya existe un área con ese nombre.");
            }
        }

        private bool AreaExists(int id)
        {
            return _context.Areas.Any(e => e.Id == id);
        }
    }
}