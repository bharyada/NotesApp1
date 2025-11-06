using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteApp.Models;

namespace NoteApp.Controllers
{
    public class NotesController : Controller
    {
        private readonly NoteDbContext _context;

        public NotesController(NoteDbContext context)
        {
            _context = context;
        }
        // GET: NotesController

        public async Task<IActionResult> Index()
        {
            var notes = await _context.Notes.ToListAsync();
            return View(notes);
        }


        // GET: NotesController/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        // GET: NotesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: NotesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Notes note)
        {
            if (ModelState.IsValid)
            {
                note.Id = Guid.NewGuid();
                note.CreatedAt = DateTime.UtcNow;
                _context.Notes.Add(note);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }


        // GET: NotesController/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();
            return View(note);

        }

        // POST: NotesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Notes note)
        {

            if (!ModelState.IsValid) return View(note);
            _context.Update(note);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        // GET: NotesController/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }


        // POST: NotesController/Delete/5

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note != null)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
