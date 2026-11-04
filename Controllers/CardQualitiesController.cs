
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _001241528_Mason_Tehrani_Capstone.Models;
using _001241528_Mason_Tehrani_Capstone.Data;

public class CardQualitiesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CardQualitiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CARDQUALITYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.CardQualities.ToListAsync());
    }

    // GET: CARDQUALITYS/Details/5
    public async Task<IActionResult> Details(uint? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cardquality = await _context.CardQualities
            .FirstOrDefaultAsync(m => m.QualityID == id);
        if (cardquality == null)
        {
            return NotFound();
        }

        return View(cardquality);
    }

    // GET: CARDQUALITYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CARDQUALITYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("QualityID,QualityName")] CardQuality cardquality)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cardquality);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cardquality);
    }

    // GET: CARDQUALITYS/Edit/5
    public async Task<IActionResult> Edit(uint? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cardquality = await _context.CardQualities.FindAsync(id);
        if (cardquality == null)
        {
            return NotFound();
        }
        return View(cardquality);
    }

    // POST: CARDQUALITYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(uint? qualityid, [Bind("QualityID,QualityName")] CardQuality cardquality)
    {
        if (qualityid != cardquality.QualityID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cardquality);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CardQualityExists(cardquality.QualityID))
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
        return View(cardquality);
    }

    // GET: CARDQUALITYS/Delete/5
    public async Task<IActionResult> Delete(uint? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cardquality = await _context.CardQualities
            .FirstOrDefaultAsync(m => m.QualityID == id);
        if (cardquality == null)
        {
            return NotFound();
        }

        return View(cardquality);
    }

    // POST: CARDQUALITYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(uint? id)
    {
        var cardquality = await _context.CardQualities.FindAsync(id);
        if (cardquality != null)
        {
            _context.CardQualities.Remove(cardquality);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CardQualityExists(uint? id)
    {
        return _context.CardQualities.Any(e => e.QualityID == id);
    }
}
