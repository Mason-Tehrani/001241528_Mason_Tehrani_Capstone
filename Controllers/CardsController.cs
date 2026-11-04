using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;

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
    private readonly EntryLogger _entryLogger;

    public CardsController(
        ApplicationDbContext context,
        EntryLogger entryLogger)
    {
        _context = context;
        _entryLogger = entryLogger;
    }


    public async Task<IActionResult> Index(
        string sortColumn = "UserName",
        string sortDirection = "asc",
        int page = 1)
    {
        var cards = await _context.Cards.ToListAsync();

        // Get usernames and convert string IDs to GUIDs
        var users = await _context.Users
            .Select(u => new
            {
                u.Id,
                u.UserName
            })
            .ToListAsync();

        var userNames = users
            .Where(u => Guid.TryParse(u.Id, out _))
            .ToDictionary(
                u => Guid.Parse(u.Id),
                u => u.UserName ?? "Unknown User"
            );

        var rarities = await _context.CardRarities
            .ToListAsync();

        var rarityNames = rarities
            .ToDictionary(
                r => (int)r.RarityID,
                r => r.RarityName
            );

        var qualities = await _context.CardQualities
            .ToListAsync();

        var qualityNames = qualities
            .ToDictionary(
                q => (int)q.QualityID,
                q => q.QualityName
            );

        // Sorting
        sortDirection = sortDirection?.ToLower() == "desc"
            ? "desc"
            : "asc";

        bool descending = sortDirection == "desc";

        IEnumerable<Card> sortedCards = sortColumn switch
        {
            "UserName" => descending
                ? cards.OrderByDescending(c =>
                    userNames.GetValueOrDefault(c.UserAccountId, ""))
                : cards.OrderBy(c =>
                    userNames.GetValueOrDefault(c.UserAccountId, "")),

            "CardRarity" => descending
                ? cards.OrderByDescending(c =>
                    rarityNames.GetValueOrDefault(c.CardRarityId, ""))
                : cards.OrderBy(c =>
                    rarityNames.GetValueOrDefault(c.CardRarityId, "")),

            "CardQuality" => descending
                ? cards.OrderByDescending(c =>
                    qualityNames.GetValueOrDefault(c.CardQualityId, ""))
                : cards.OrderBy(c =>
                    qualityNames.GetValueOrDefault(c.CardQualityId, "")),

            "CardQuantity" => descending
                ? cards.OrderByDescending(c => c.CardQuantity)
                : cards.OrderBy(c => c.CardQuantity),

            "YgoProId" => descending
                ? cards.OrderByDescending(c => c.YgoProId)
                : cards.OrderBy(c => c.YgoProId),

            "ImageId" => descending
                ? cards.OrderByDescending(c => c.ImageId)
                : cards.OrderBy(c => c.ImageId),

            "SetCode" => descending
                ? cards.OrderByDescending(c => c.SetCode)
                : cards.OrderBy(c => c.SetCode),

            _ => cards.OrderBy(c =>
                userNames.GetValueOrDefault(c.UserAccountId, ""))
        };

        // Pagination
        const int pageSize = 10;

        int totalItems = cards.Count;

        int totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize
        );

        page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

        var pagedCards = sortedCards
    .OrderBy(c => 0)
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToList();

        // Pass values to view
        ViewBag.UserNames = userNames;
        ViewBag.RarityNames = rarityNames;
        ViewBag.QualityNames = qualityNames;

        ViewBag.CurrentSort = sortColumn;
        ViewBag.SortDirection = sortDirection;

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;

        return View(pagedCards);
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
        [Bind("CardRarityId,CardQualityId,CardQuantity,YgoProId,ImageId,SetCode")]
    Card card)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out Guid userGuid))
            return Forbid();

        card.UserAccountId = userGuid;
        card.CardEntryId = Guid.NewGuid();
        card.CardTableId = 1;

        ModelState.Remove(nameof(Card.UserAccountId));
        ModelState.Remove(nameof(Card.CardEntryId));
        ModelState.Remove(nameof(Card.CardTableId));

        if (ModelState.IsValid)
        {
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            // Log successful creation
            await _entryLogger.AddEntryAsync(
                userGuid,
                "Created a new card : " + card.CardEntryId
            );

            return RedirectToAction(nameof(Index));
        }

        await LoadDropdowns();

        return View(card);
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(Guid? cardentryid)
    {
        if (cardentryid == null)
            return NotFound();

        var card = await _context.Cards.FindAsync(cardentryid);

        if (card == null)
            return NotFound();

        // Only the card owner can edit
        if (!IsCardOwner(card))
            return Forbid();

        // Load rarity and quality dropdowns
        await LoadDropdowns();

        return View(card);
    }

    // POST: CARDS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
      Guid? cardentryid,
      [Bind("CardEntryId,CardRarityId,CardQualityId,CardQuantity,YgoProId,ImageId,SetCode")]
    Card updatedCard)
    {
        if (cardentryid == null ||
            cardentryid != updatedCard.CardEntryId)
        {
            return NotFound();
        }

        // Retrieve the existing card from the database
        var card = await _context.Cards.FindAsync(cardentryid);

        if (card == null)
            return NotFound();

        // Verify ownership before updating
        if (!IsCardOwner(card))
            return Forbid();

        // Update only editable fields
        card.CardRarityId = updatedCard.CardRarityId;
        card.CardQualityId = updatedCard.CardQualityId;
        card.CardQuantity = updatedCard.CardQuantity;
        card.YgoProId = updatedCard.YgoProId;
        card.ImageId = updatedCard.ImageId;
        card.SetCode = updatedCard.SetCode;

        // Server-controlled fields remain unchanged:
        // CardEntryId, UserAccountId, CardTableId

        ModelState.Remove(nameof(Card.UserAccountId));
        ModelState.Remove(nameof(Card.CardTableId));

        if (ModelState.IsValid)
        {
            try
            {
                await _context.SaveChangesAsync();

                // Log successful edit
                await _entryLogger.AddEntryAsync(
                    card.UserAccountId,
                    "Edited an existing card : " + card.CardEntryId
                );

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CardExists(card.CardEntryId))
                    return NotFound();

                throw;
            }
        }

        await LoadDropdowns();



        return View(card);
    }

    // GET: CARDS/Delete/5
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Delete(Guid? cardentryid)
    {
        if (cardentryid == null)
            return NotFound();

        var card = await _context.Cards
            .FirstOrDefaultAsync(c => c.CardEntryId == cardentryid);

        if (card == null)
            return NotFound();

        // Only the owner can access the delete page
        if (!IsCardOwner(card))
            return Forbid();

        return View(card);
    }

    // POST: CARDS/Delete/5
    [Authorize]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid? cardentryid)
    {
        if (cardentryid == null)
            return NotFound();

        var card = await _context.Cards.FindAsync(cardentryid);

        if (card == null)
            return NotFound();

        var userGuid = card.UserAccountId;

        // Verify ownership before deleting
        if (!IsCardOwner(card))
            return Forbid();

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();

        await _entryLogger.AddEntryAsync(
            userGuid,
            "deleted a card : " + cardentryid
        );


        return RedirectToAction(nameof(Index));
    }

    private bool CardExists(System.Guid? cardentryid)
    {
        return _context.Cards.Any(e => e.CardEntryId == cardentryid);
    }

    private bool IsCardOwner(Card card)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userId, out Guid userGuid)
            && card.UserAccountId == userGuid;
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
