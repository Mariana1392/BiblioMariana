
using BiblioMariana.Data;
using BiblioMariana.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioMariana.Controllers
{
    public class PrestamosController : Controller
    {
        private readonly BiblioContext _context;
        public PrestamosController(BiblioContext context) => _context = context;

        // GET: Prestamos
        public async Task<IActionResult> Index()
        {
            var prestamos = _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario);
            return View(await prestamos.ToListAsync());
        }


        // GET: Prestamos/Create
        public IActionResult Create()
        {
            ViewBag.Libros = _context.Libros.ToList();
            ViewBag.Usuarios = _context.Usuarios.ToList();
            return View();
        }

        // POST: Prestamos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PrestamoId,FechaInicio,FechaFin,LibroId,UsuarioId")] Prestamo prestamo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(prestamo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Libros = _context.Libros.ToList();
            ViewBag.Usuarios = _context.Usuarios.ToList();
            return View(prestamo);
        }

        // GET: Prestamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();

            ViewBag.Libros = _context.Libros.ToList();
            ViewBag.Usuarios = _context.Usuarios.ToList();
            return View(prestamo);
        }

        // POST: Prestamos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PrestamoId,FechaInicio,FechaFin,LibroId,UsuarioId")] Prestamo prestamo)
        {
            if (id != prestamo.PrestamoId) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(prestamo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Prestamos.Any(e => e.PrestamoId == prestamo.PrestamoId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Libros = _context.Libros.ToList();
            ViewBag.Usuarios = _context.Usuarios.ToList();
            return View(prestamo);
        }

        // GET: Prestamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.PrestamoId == id);
            if (prestamo == null) return NotFound();
            return View(prestamo);
        }

        // POST: Prestamos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null) _context.Prestamos.Remove(prestamo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}