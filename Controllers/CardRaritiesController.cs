
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _001241528_Mason_Tehrani_Capstone.Models;
using _001241528_Mason_Tehrani_Capstone.Data;

public class CardRaritiesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CardRaritiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CARDRARITYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.CardRarities.ToListAsync());
    }

    // GET: CARDRARITYS/Details/5
    public async Task<IActionResult> Details(uint? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cardrarity = await _context.CardRarities
            .FirstOrDefaultAsync(m => m.RarityID == id);
        if (cardrarity == null)
        {
            return NotFound();
        }

        return View(cardrarity);
    }

    // GET: CARDRARITYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CARDRARITYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RarityID,RarityName")] CardRarity cardrarity)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cardrarity);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cardrarity);
    }

    // GET: CARDRARITYS/Edit/5
    public async Task<IActionResult> Edit(uint? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cardrarity = await _context.CardRarities.FindAsync(id);
        if (cardrarity == null)
        {
            return NotFound();
        }
        return View(cardrarity);
    }

    // POST: CARDRARITYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(uint? rarityid, [Bind("RarityID,RarityName")] CardRarity cardrarity)
    {
        if (rarityid != cardrarity.RarityID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cardrarity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CardRarityExists(cardrarity.RarityID))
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
        return View(cardrarity);
    }

    // GET: CARDRARITYS/Delete/5
    public async Task<IActionResult> Delete(uint? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cardrarity = await _context.CardRarities
            .FirstOrDefaultAsync(m => m.RarityID == id);
        if (cardrarity == null)
        {
            return NotFound();
        }

        return View(cardrarity);
    }

    // POST: CARDRARITYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(uint? id)
    {
        var cardrarity = await _context.CardRarities.FindAsync(id);
        if (cardrarity != null)
        {
            _context.CardRarities.Remove(cardrarity);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CardRarityExists(uint? rarityid)
    {
        return _context.CardRarities.Any(e => e.RarityID == rarityid);
    }
}
