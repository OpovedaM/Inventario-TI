using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventarioTI.Web.Data;
using InventarioTI.Web.Models;

namespace InventarioTI.Web.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmpleadosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Empleados  -> lista de empleados con su área
        public async Task<IActionResult> Index()
        {
            var empleados = await _context.Empleados
                .Include(e => e.Area)
                .OrderBy(e => e.Apellidos)
                .ToListAsync();
            return View(empleados);
        }

        // GET: Empleados/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // GET: Empleados/Create  -> formulario vacío (Activo marcado por defecto)
        public IActionResult Create()
        {
            CargarAreas();
            return View(new Empleado());
        }

        // POST: Empleados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombres,Apellidos,Documento,Correo,Cargo,Activo,AreaId")] Empleado empleado)
        {
            NormalizarTextos(empleado);
            await ValidarDocumentoUnicoAsync(empleado);

            if (ModelState.IsValid)
            {
                _context.Add(empleado);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            CargarAreas(empleado.AreaId);
            return View(empleado);
        }

        // GET: Empleados/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return NotFound();
            }

            CargarAreas(empleado.AreaId);
            return View(empleado);
        }

        // POST: Empleados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombres,Apellidos,Documento,Correo,Cargo,Activo,AreaId")] Empleado empleado)
        {
            if (id != empleado.Id)
            {
                return NotFound();
            }
            NormalizarTextos(empleado);

            await ValidarDocumentoUnicoAsync(empleado);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empleado);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpleadoExists(empleado.Id))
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

            CargarAreas(empleado.AreaId);
            return View(empleado);
        }

        // GET: Empleados/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // POST: Empleados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Llena la lista desplegable de áreas, ordenada por nombre
        private void CargarAreas(int? areaSeleccionada = null)
        {
            ViewData["AreaId"] = new SelectList(
                _context.Areas.OrderBy(a => a.Nombre), "Id", "Nombre", areaSeleccionada);
        }
                // Quita los espacios sobrantes al inicio y al final de los textos
        private static void NormalizarTextos(Empleado empleado)
        {
            empleado.Nombres = empleado.Nombres?.Trim() ?? string.Empty;
            empleado.Apellidos = empleado.Apellidos?.Trim() ?? string.Empty;
            empleado.Cargo = empleado.Cargo?.Trim();
            empleado.Correo = empleado.Correo?.Trim();
        }

        // Revisa si ya existe OTRO empleado con el mismo documento
        private async Task ValidarDocumentoUnicoAsync(Empleado empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.Documento))
            {
                return;
            }

            empleado.Documento = empleado.Documento.Trim();

            bool documentoRepetido = await _context.Empleados
                .AnyAsync(e => e.Id != empleado.Id && e.Documento == empleado.Documento);

            if (documentoRepetido)
            {
                ModelState.AddModelError(nameof(Empleado.Documento), "Ya existe un empleado con ese documento.");
            }
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.Id == id);
        }
    }
}