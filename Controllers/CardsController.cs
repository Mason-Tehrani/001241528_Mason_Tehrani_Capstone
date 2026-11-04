using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


public class CardsController : Controller
{
    private async Task LoadDropdowns()
    {
        ViewBag.CardRarities = new SelectList(
            await _context.CardRarities.ToListAsync(),
            "RarityID",
            "RarityName"
        );

        ViewBag.CardQualities = new SelectList(
            await _context.CardQualities.ToListAsync(),
            "QualityID",
            "QualityName"
        );
    }

    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public CardsController(ApplicationDbContext context )
    {
        _context = context;
    }

    // GET: CARDS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Cards.ToListAsync());
    }

    // GET: CARDS/Details/5
    public async Task<IActionResult> Details(System.Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var card = await _context.Cards
            .FirstOrDefaultAsync(m => m.CardEntryId == cardentryid);
        if (card == null)
        {
            return NotFound();
        }

        return View(card);
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDropdowns();
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
     [Bind("CardTableId,CardRarityId,CardQualityId,CardQuantity,YgoProId,ImageId,SetCode")]
    Card card)
    {
        // Get the logged-in user's ID from their claims
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out Guid userGuid))
        {
            return Forbid();
        }

        // Assign the logged-in user to the card
        card.UserAccountId = userGuid;

        // Generate a unique card ID
        card.CardEntryId = Guid.NewGuid();

        // Remove validation errors for server-assigned fields
        ModelState.Remove(nameof(Card.UserAccountId));
        ModelState.Remove(nameof(Card.CardEntryId));

        if (ModelState.IsValid)
        {
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Reload dropdowns if validation fails
        await LoadDropdowns();

        return View(card);
    }

    // GET: CARDS/Edit/5
    public async Task<IActionResult> Edit(System.Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var card = await _context.Cards.FindAsync(cardentryid);
        if (card == null)
        {
            return NotFound();
        }
        return View(card);
    }

    // POST: CARDS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(System.Guid? cardentryid, [Bind("CardEntryId,UserAccountId,CardTableId,CardRarityId,CardQualityId,CardQuantity,YgoProId,ImageId,SetCode")] Card card)
    {
        if (cardentryid != card.CardEntryId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(card);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CardExists(card.CardEntryId))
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
        return View(card);
    }

    // GET: CARDS/Delete/5
    public async Task<IActionResult> Delete(System.Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var card = await _context.Cards
            .FirstOrDefaultAsync(m => m.CardEntryId == cardentryid);
        if (card == null)
        {
            return NotFound();
        }

        return View(card);
    }

    // POST: CARDS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Guid? cardentryid)
    {
        var card = await _context.Cards.FindAsync(cardentryid);
        if (card != null)
        {
            _context.Cards.Remove(card);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CardExists(System.Guid? cardentryid)
    {
        return _context.Cards.Any(e => e.CardEntryId == cardentryid);
    }
}

//API controller. not used currently, buy will be used for future projects

[Route("api/[controller]")]
[ApiController]
public class CardsAPIController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public CardsAPIController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Card
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Card>>> GetCard()
    {
        return await _context.Cards.ToListAsync();
    }

    // GET: api/Card/5
    [HttpGet("{cardentryid}")]
    public async Task<ActionResult<Card>> GetCard(System.Guid cardentryid)
    {
        var card = await _context.Cards.FindAsync(cardentryid);

        if (card == null)
        {
            return NotFound();
        }

        return card;
    }

    // PUT: api/Card/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{cardentryid}")]
    public async Task<IActionResult> PutCard(System.Guid? cardentryid, Card card)
    {
        if (cardentryid != card.CardEntryId)
        {
            return BadRequest();
        }

        _context.Entry(card).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CardExists(cardentryid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Card
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Card>> PostCard(Card card)
    {
        _context.Cards.Add(card);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCard", new { cardentryid = card.CardEntryId }, card);
    }

    // DELETE: api/Card/5
    [HttpDelete("{cardentryid}")]
    public async Task<IActionResult> DeleteCard(System.Guid? cardentryid)
    {
        var card = await _context.Cards.FindAsync(cardentryid);
        if (card == null)
        {
            return NotFound();
        }

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CardExists(System.Guid? cardentryid)
    {
        return _context.Cards.Any(e => e.CardEntryId == cardentryid);
    }
}
