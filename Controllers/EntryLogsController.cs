
using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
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

   
}
