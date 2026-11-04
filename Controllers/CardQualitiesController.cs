
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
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

    // Everyone can view card qualities
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _context.CardQualities.ToListAsync());
    }


    // Only admins can access Create
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Only admins can create card qualities
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("QualityName")] CardQuality cardquality)
    {
        if (ModelState.IsValid)
        {
            _context.CardQualities.Add(cardquality);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(cardquality);
    }

    // Only admins can access Edit
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(uint? id)
    {
        if (id == null)
            return NotFound();

        var cardquality = await _context.CardQualities.FindAsync(id);

        if (cardquality == null)
            return NotFound();

        return View(cardquality);
    }

    // Only admins can edit card qualities
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        uint? id,
        [Bind("QualityID,QualityName")] CardQuality updatedQuality)
    {
        if (id == null || id != updatedQuality.QualityID)
            return NotFound();

        var cardquality = await _context.CardQualities.FindAsync(id);

        if (cardquality == null)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                cardquality.QualityName = updatedQuality.QualityName;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CardQualityExists(updatedQuality.QualityID))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(updatedQuality);
    }

    // Only admins can access Delete
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(uint? id)
    {
        if (id == null)
            return NotFound();

        var cardquality = await _context.CardQualities
            .FirstOrDefaultAsync(q => q.QualityID == id);

        if (cardquality == null)
            return NotFound();

        return View(cardquality);
    }

    // Only admins can delete card qualities
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(uint? id)
    {
        if (id == null)
            return NotFound();

        var cardquality = await _context.CardQualities.FindAsync(id);

        if (cardquality == null)
            return NotFound();

        _context.CardQualities.Remove(cardquality);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool CardQualityExists(uint id)
    {
        return _context.CardQualities
            .Any(q => q.QualityID == id);
    }
}
