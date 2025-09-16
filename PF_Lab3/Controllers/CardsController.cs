using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PF_Lab3.Data;
using PF_Lab3.Models;
using System.Threading.Tasks;

namespace PF_Lab3.Controllers
{
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;

        public CardsController(GreedDbContext context)
        {
            _context = context;
        }

        // GET: Cards
        public async Task<IActionResult> Index()
        {
            // TODO: Display a list of all cards
            return View(await _context.Cards.ToListAsync());
        }

        // GET: Cards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            // TODO: Display details for a specific card
            if (id == null) return NotFound();
            var card = await _context.Cards.FirstOrDefaultAsync(m => m.Id == id);
            if (card == null) return NotFound();
            return View(card);
        }

        [Authorize]
        // GET: Cards/Create
        public IActionResult Create()
        {
            // TODO: Show form to create a new card
            return View();
        }

        [Authorize]
        // POST: Cards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Rarity,CharacterImage,Description")] Card card)
        {
            // TODO: Add logic to create a new card
            if (ModelState.IsValid)
            {
                _context.Add(card);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        [Authorize]
        // GET: Cards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            // TODO: Show form to edit an existing card
            if (id == null) return NotFound();
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();
            return View(card);
        }

        [Authorize]
        // POST: Cards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Rarity,CharacterImage,Description")] Card card)
        {
            // TODO: Add logic to update an existing card
            if (id != card.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Cards.Any(e => e.Id == card.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        [Authorize]
        // GET: Cards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            // TODO: Show confirmation to delete a card
            if (id == null) return NotFound();
            var card = await _context.Cards.FirstOrDefaultAsync(m => m.Id == id);
            if (card == null) return NotFound();
            return View(card);
        }

        [Authorize]
        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // TODO: Add logic to delete a card
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}