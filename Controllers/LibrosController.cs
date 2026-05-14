using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebSegundocorte.Data;
using WebSegundocorte.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.Linq;

namespace WebSegundocorte.Controllers
{
    public class LibrosController : Controller
    {
        private readonly AppDbContext _context;

        public LibrosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Libros
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Libros.Include(l => l.Libreria).ToListAsync();
            return View(libros);
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _context.Libros
                .Include(l => l.Libreria)
                .FirstOrDefaultAsync(m => m.LibroId == id.Value);

            if (libro == null) return NotFound();

            return View(libro);
        }

        // GET: Libros/Create
        public IActionResult Create()
        {
            ViewData["LibreriaId"] = new SelectList(_context.Librerias, "Id", "Nombre");
            return View();
        }

        // POST: Libros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LibroId,LibreriaId,Tipo,Genero")] Libros libro)
        {
            if (ModelState.IsValid)
            {
                _context.Add(libro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LibreriaId"] = new SelectList(_context.Librerias, "Id", "Nombre", libro.LibreriaId);
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _context.Libros.FindAsync(id.Value);
            if (libro == null) return NotFound();

            ViewData["LibreriaId"] = new SelectList(_context.Librerias, "Id", "Nombre", libro.LibreriaId);
            return View(libro);
        }

        // POST: Libros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LibroId,LibreriaId,Tipo,Genero")] Libros libro)
        {
            if (id != libro.LibroId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(libro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LibrosExists(libro.LibroId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LibreriaId"] = new SelectList(_context.Librerias, "Id", "Nombre", libro.LibreriaId);
            return View(libro);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _context.Libros
                .Include(l => l.Libreria)
                .FirstOrDefaultAsync(m => m.LibroId == id.Value);
            if (libro == null) return NotFound();

            return View(libro);
        }

        // POST: Libros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LibrosExists(int id)
        {
            return _context.Libros.Any(e => e.LibroId == id);
        }
    }
}
