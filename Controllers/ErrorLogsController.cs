
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _001241528_Mason_Tehrani_Capstone.Models;
using _001241528_Mason_Tehrani_Capstone.Data;

public class ErrorLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ErrorLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ERRORLOGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ErrorLogs.ToListAsync());
    }

    // GET: ERRORLOGS/Details/5
    public async Task<IActionResult> Details(System.Guid? errorid)
    {
        if (errorid == null)
        {
            return NotFound();
        }

        var errorlog = await _context.ErrorLogs
            .FirstOrDefaultAsync(m => m.ErrorId == errorid);
        if (errorlog == null)
        {
            return NotFound();
        }

        return View(errorlog);
    }

    // GET: ERRORLOGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ERRORLOGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ErrorId,Message,EntryDate,ErrorCode,ErrorMsg")] ErrorLog errorlog)
    {
        if (ModelState.IsValid)
        {
            _context.Add(errorlog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(errorlog);
    }

    // GET: ERRORLOGS/Edit/5
    public async Task<IActionResult> Edit(System.Guid? errorid)
    {
        if (errorid == null)
        {
            return NotFound();
        }

        var errorlog = await _context.ErrorLogs.FindAsync(errorid);
        if (errorlog == null)
        {
            return NotFound();
        }
        return View(errorlog);
    }

    // POST: ERRORLOGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(System.Guid? errorid, [Bind("ErrorId,Message,EntryDate,ErrorCode,ErrorMsg")] ErrorLog errorlog)
    {
        if (errorid != errorlog.ErrorId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(errorlog);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ErrorLogExists(errorlog.ErrorId))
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
        return View(errorlog);
    }

    // GET: ERRORLOGS/Delete/5
    public async Task<IActionResult> Delete(System.Guid? errorid)
    {
        if (errorid == null)
        {
            return NotFound();
        }

        var errorlog = await _context.ErrorLogs
            .FirstOrDefaultAsync(m => m.ErrorId == errorid);
        if (errorlog == null)
        {
            return NotFound();
        }

        return View(errorlog);
    }

    // POST: ERRORLOGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Guid? errorid)
    {
        var errorlog = await _context.ErrorLogs.FindAsync(errorid);
        if (errorlog != null)
        {
            _context.ErrorLogs.Remove(errorlog);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ErrorLogExists(System.Guid? errorid)
    {
        return _context.ErrorLogs.Any(e => e.ErrorId == errorid);
    }
}
