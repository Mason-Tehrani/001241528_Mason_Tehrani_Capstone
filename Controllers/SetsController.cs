
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _001241528_Mason_Tehrani_Capstone.Models;
using _001241528_Mason_Tehrani_Capstone.Data;

public class SetsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SetsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SETS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Set.ToListAsync());
    }

    // GET: SETS/Details/5
    public async Task<IActionResult> Details(System.Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var set = await _context.Set
            .FirstOrDefaultAsync(m => m.CardEntryId == cardentryid);
        if (set == null)
        {
            return NotFound();
        }

        return View(set);
    }

    // GET: SETS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SETS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CardEntryId,SetName,SetCode")] Set set)
    {
        if (ModelState.IsValid)
        {
            _context.Add(set);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(set);
    }

    // GET: SETS/Edit/5
    public async Task<IActionResult> Edit(System.Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var set = await _context.Set.FindAsync(cardentryid);
        if (set == null)
        {
            return NotFound();
        }
        return View(set);
    }

    // POST: SETS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(System.Guid? cardentryid, [Bind("CardEntryId,SetName,SetCode")] Set set)
    {
        if (cardentryid != set.CardEntryId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(set);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SetExists(set.CardEntryId))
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
        return View(set);
    }

    // GET: SETS/Delete/5
    public async Task<IActionResult> Delete(System.Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var set = await _context.Set
            .FirstOrDefaultAsync(m => m.CardEntryId == cardentryid);
        if (set == null)
        {
            return NotFound();
        }

        return View(set);
    }

    // POST: SETS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Guid? cardentryid)
    {
        var set = await _context.Set.FindAsync(cardentryid);
        if (set != null)
        {
            _context.Set.Remove(set);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SetExists(System.Guid? cardentryid)
    {
        return _context.Set.Any(e => e.CardEntryId == cardentryid);
    }
}
