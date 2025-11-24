using Digital_Academy_Fusion.Data;
using Digital_Academy_Fusion.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SysInventarioDeploy.Models;

namespace Digital_Academy_Fusion.Controllers
{
    public class DocentesController : Controller
    {
        private readonly InventarioContext _context;

        public DocentesController(InventarioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Docentes.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var docente = await _context.Docentes.FirstOrDefaultAsync(d => d.Id == id);
            if (docente == null) return NotFound();

            return View(docente);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Docentes docente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(docente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(docente);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var docente = await _context.Docentes.FindAsync(id);
            if (docente == null) return NotFound();

            return View(docente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Docentes docente)
        {
            if (id != docente.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(docente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(docente);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var docente = await _context.Docentes.FirstOrDefaultAsync(d => d.Id == id);
            if (docente == null) return NotFound();

            return View(docente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var docente = await _context.Docentes.FindAsync(id);
            if (docente != null)
            {
                _context.Docentes.Remove(docente);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

