
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _001241528_Mason_Tehrani_Capstone.Models;
using _001241528_Mason_Tehrani_Capstone.Data;

public class EntryLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EntryLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ENTRYLOGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.EntryLogs.ToListAsync());
    }

    // GET: ENTRYLOGS/Details/5
    public async Task<IActionResult> Details(System.Guid? entrylogid)
    {
        if (entrylogid == null)
        {
            return NotFound();
        }

        var entrylog = await _context.EntryLogs
            .FirstOrDefaultAsync(m => m.EntryLogID == entrylogid);
        if (entrylog == null)
        {
            return NotFound();
        }

        return View(entrylog);
    }

    // GET: ENTRYLOGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ENTRYLOGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EntryLogID,EntryDate,UserID")] EntryLog entrylog)
    {
        if (ModelState.IsValid)
        {
            _context.Add(entrylog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(entrylog);
    }

    // GET: ENTRYLOGS/Edit/5
    public async Task<IActionResult> Edit(System.Guid? entrylogid)
    {
        if (entrylogid == null)
        {
            return NotFound();
        }

        var entrylog = await _context.EntryLogs.FindAsync(entrylogid);
        if (entrylog == null)
        {
            return NotFound();
        }
        return View(entrylog);
    }

    // POST: ENTRYLOGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(System.Guid? entrylogid, [Bind("EntryLogID,EntryDate,UserID")] EntryLog entrylog)
    {
        if (entrylogid != entrylog.EntryLogID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(entrylog);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EntryLogExists(entrylog.EntryLogID))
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
        return View(entrylog);
    }

    // GET: ENTRYLOGS/Delete/5
    public async Task<IActionResult> Delete(System.Guid? entrylogid)
    {
        if (entrylogid == null)
        {
            return NotFound();
        }

        var entrylog = await _context.EntryLogs
            .FirstOrDefaultAsync(m => m.EntryLogID == entrylogid);
        if (entrylog == null)
        {
            return NotFound();
        }

        return View(entrylog);
    }

    // POST: ENTRYLOGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Guid? entrylogid)
    {
        var entrylog = await _context.EntryLogs.FindAsync(entrylogid);
        if (entrylog != null)
        {
            _context.EntryLogs.Remove(entrylog);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EntryLogExists(System.Guid? entrylogid)
    {
        return _context.EntryLogs.Any(e => e.EntryLogID == entrylogid);
    }
}
