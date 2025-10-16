using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NIAS.Data;
using NIAS.Models;

namespace NIAS.Areas.controlPanle.Controllers
{
    [Area("controlPanle")]
    public class NewsEventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NewsEventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: controlPanle/NewsEvents
        public async Task<IActionResult> Index()
        {
            return View(await _context.NewsEvents.ToListAsync());
        }

        // GET: controlPanle/NewsEvents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsEvent = await _context.NewsEvents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (newsEvent == null)
            {
                return NotFound();
            }

            return View(newsEvent);
        }

        // GET: controlPanle/NewsEvents/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: controlPanle/NewsEvents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,FormattedContent,PublishDate,Type,IsActive,ImagePath,CreatedAt,UpdatedAt")] NewsEvent newsEvent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(newsEvent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(newsEvent);
        }

        // GET: controlPanle/NewsEvents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsEvent = await _context.NewsEvents.FindAsync(id);
            if (newsEvent == null)
            {
                return NotFound();
            }
            return View(newsEvent);
        }

        // POST: controlPanle/NewsEvents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,FormattedContent,PublishDate,Type,IsActive,ImagePath,CreatedAt,UpdatedAt")] NewsEvent newsEvent)
        {
            if (id != newsEvent.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(newsEvent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NewsEventExists(newsEvent.Id))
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
            return View(newsEvent);
        }

        // GET: controlPanle/NewsEvents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsEvent = await _context.NewsEvents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (newsEvent == null)
            {
                return NotFound();
            }

            return View(newsEvent);
        }

        // POST: controlPanle/NewsEvents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var newsEvent = await _context.NewsEvents.FindAsync(id);
            if (newsEvent != null)
            {
                _context.NewsEvents.Remove(newsEvent);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NewsEventExists(int id)
        {
            return _context.NewsEvents.Any(e => e.Id == id);
        }
    }
}
