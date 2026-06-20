using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1_Lizarbe_Ronald.Data;
using T1_Lizarbe_Ronald.Models;

namespace T1_Lizarbe_Ronald.Controllers
{
    // 3.4 Capa controladora: gestiona el CRUD completo de Distribuidor.
    public class DistribuidoresController : Controller
    {
        private readonly AppDbContext _context;

        public DistribuidoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Distribuidores
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Distribuidores.ToListAsync();
            return View(lista);
        }

        // GET: Distribuidores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var distribuidor = await _context.Distribuidores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (distribuidor == null) return NotFound();

            return View(distribuidor);
        }

        // GET: Distribuidores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Distribuidores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreDistribuidor,RazonSocial,Telefono,AnioInicioOperacion,Contacto")] Distribuidor distribuidor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(distribuidor);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Distribuidor registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(distribuidor);
        }

        // GET: Distribuidores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var distribuidor = await _context.Distribuidores.FindAsync(id);
            if (distribuidor == null) return NotFound();

            return View(distribuidor);
        }

        // POST: Distribuidores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreDistribuidor,RazonSocial,Telefono,AnioInicioOperacion,Contacto")] Distribuidor distribuidor)
        {
            if (id != distribuidor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(distribuidor);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Distribuidor actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DistribuidorExists(distribuidor.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(distribuidor);
        }

        // GET: Distribuidores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var distribuidor = await _context.Distribuidores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (distribuidor == null) return NotFound();

            return View(distribuidor);
        }

        // POST: Distribuidores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var distribuidor = await _context.Distribuidores.FindAsync(id);
            if (distribuidor != null)
            {
                _context.Distribuidores.Remove(distribuidor);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Distribuidor eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DistribuidorExists(int id)
        {
            return _context.Distribuidores.Any(e => e.Id == id);
        }
    }
}
