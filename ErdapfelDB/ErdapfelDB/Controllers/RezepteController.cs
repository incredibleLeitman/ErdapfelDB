using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ErdapfelDB.Models;

namespace ErdapfelDB.Controllers
{
    public class RezepteController : Controller
    {
        private readonly GerichteContext _context;

        public RezepteController(GerichteContext context)
        {
            _context = context;
        }

        // GET: Rezepte
        public async Task<IActionResult> Index()
        {
            return View(await _context.Rezepte.ToListAsync());
        }

        // GET: Rezepte/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rezept = await _context.Rezepte
                .SingleOrDefaultAsync(m => m.Id == id);
            if (rezept == null)
            {
                return NotFound();
            }

            return View(rezept);
        }

        // GET: Rezepte/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Rezepte/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] Rezept rezept)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rezept);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rezept);
        }

        // GET: Rezepte/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rezept = await _context.Rezepte.SingleOrDefaultAsync(m => m.Id == id);
            if (rezept == null)
            {
                return NotFound();
            }
            return View(rezept);
        }

        // POST: Rezepte/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Rezept rezept)
        {
            if (id != rezept.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rezept);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RezeptExists(rezept.Id))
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
            return View(rezept);
        }

        // GET: Rezepte/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rezept = await _context.Rezepte
                .SingleOrDefaultAsync(m => m.Id == id);
            if (rezept == null)
            {
                return NotFound();
            }

            return View(rezept);
        }

        // POST: Rezepte/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rezept = await _context.Rezepte.SingleOrDefaultAsync(m => m.Id == id);
            _context.Rezepte.Remove(rezept);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RezeptExists(int id)
        {
            return _context.Rezepte.Any(e => e.Id == id);
        }
    }
}
