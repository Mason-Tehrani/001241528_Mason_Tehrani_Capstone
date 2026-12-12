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


    // GET: Cards/Index
    [HttpGet]
    public async Task<IActionResult> Index(
        string sortColumn = "UserName",
        string sortDirection = "asc",
        int page = 1,
        string searchString = "")
    {
        return await LoadCards(
            sortColumn,
            sortDirection,
            page,
            searchString,
            false
        );
    }

    // GET: Cards/MyCards
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyCards(
        string sortColumn = "UserName",
        string sortDirection = "asc",
        int page = 1,
        string searchString = "")
    {
        return await LoadCards(
            sortColumn,
            sortDirection,
            page,
            searchString,
            true
        );
    }

    private async Task<IActionResult> LoadCards(
    string sortColumn,
    string sortDirection,
    int page,
    string searchString,
    bool myCardsOnly)
    {
        // ==========================================
        // LOAD CARDS AND FILTER BY USER
        // ==========================================

        var query = _context.Cards.AsQueryable();

        if (myCardsOnly)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!Guid.TryParse(userId, out Guid userGuid))
            {
                return Forbid();
            }

            query = query.Where(
                c => c.UserAccountId == userGuid
            );
        }

        var cards = await query.ToListAsync();

        // ==========================================
        // GET CARD NAMES FROM THE YGOPRO CATALOGUE
        // ==========================================

        var cardNames = await _context.YgoProCards
            .AsNoTracking()
            .Where(y => query.Any(c => c.YgoProId == y.Id))
            .Select(y => new { y.Id, y.Name })
            .ToDictionaryAsync(
                y => (long)y.Id,
                y => y.Name ?? "Unknown Card"
            );

        // ==========================================
        // GET USERNAMES
        // ==========================================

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

        // ==========================================
        // GET CARD RARITIES
        // ==========================================

        var rarities = await _context.CardRarities
            .ToListAsync();

        var rarityNames = rarities
            .ToDictionary(
                r => (int)r.RarityID,
                r => r.RarityName
            );

        // ==========================================
        // GET CARD QUALITIES
        // ==========================================

        var qualities = await _context.CardQualities
            .ToListAsync();

        var qualityNames = qualities
            .ToDictionary(
                q => (int)q.QualityID,
                q => q.QualityName
            );

        // ==========================================
        // SEARCH FILTERING
        // ==========================================

        searchString = searchString?.Trim() ?? "";

        if (searchString.Length >= 3)
        {
            cards = cards.Where(c =>

                userNames.GetValueOrDefault(
                    c.UserAccountId, "Unknown User")
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                cardNames.GetValueOrDefault(
                    c.YgoProId, "Unknown Card")
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                rarityNames.GetValueOrDefault(
                    c.CardRarityId, "Unknown Rarity")
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                qualityNames.GetValueOrDefault(
                    c.CardQualityId, "Unknown Quality")
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                c.CardQuantity.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                c.YgoProId.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                c.ImageId.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                (c.SetCode ?? "")
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

            ).ToList();
        }

        // ==========================================
        // SORTING
        // ==========================================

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

            "CardName" => descending
                ? cards.OrderByDescending(c =>
                    cardNames.GetValueOrDefault(c.YgoProId, "Unknown Card"),
                    StringComparer.OrdinalIgnoreCase)
                : cards.OrderBy(c =>
                    cardNames.GetValueOrDefault(c.YgoProId, "Unknown Card"),
                    StringComparer.OrdinalIgnoreCase),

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

        // ==========================================
        // PAGINATION
        // ==========================================

        const int pageSize = 10;

        int totalItems = cards.Count;

        int totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize
        );

        page = Math.Max(
            1,
            Math.Min(page, Math.Max(1, totalPages))
        );

        var pagedCards = sortedCards
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // ==========================================
        // PASS VALUES TO VIEW
        // ==========================================

        ViewBag.UserNames = userNames;
        ViewBag.CardNames = cardNames;
        ViewBag.RarityNames = rarityNames;
        ViewBag.QualityNames = qualityNames;

        ViewBag.CurrentSort = sortColumn;
        ViewBag.SortDirection = sortDirection;

        ViewBag.SearchString = searchString;

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;

        ViewBag.MyCardsOnly = myCardsOnly;

        // ==========================================
        // RETURN APPROPRIATE VIEW
        // ==========================================

        return View(
            myCardsOnly ? "MyCards" : "Index",
            pagedCards
        );
    }


    // GET: Cards/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(Guid? cardentryid)
    {
        if (cardentryid == null)
        {
            return NotFound();
        }

        var card = await _context.Cards
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CardEntryId == cardentryid);

        if (card == null)
        {
            return NotFound();
        }

        // Get card rarity
        ViewBag.CardRarity = await _context.CardRarities
            .Where(r => r.RarityID == card.CardRarityId)
            .Select(r => r.RarityName)
            .FirstOrDefaultAsync();

        // Get card quality
        ViewBag.CardQuality = await _context.CardQualities
            .Where(q => q.QualityID == card.CardQualityId)
            .Select(q => q.QualityName)
            .FirstOrDefaultAsync();

        // Get card name
        ViewBag.CardName = await _context.YgoProCards
            .Where(c => c.Id == card.YgoProId)
            .Select(c => c.Name)
            .FirstOrDefaultAsync();

        // Get set name
        ViewBag.SetName = await _context.Sets
            .Where(s => s.SetCode == card.SetCode)
            .Select(s => s.SetName)
            .FirstOrDefaultAsync();

        // Get only the selected card image
        ViewBag.ImageUrl = await _context.YgoProImages
            .Where(i =>
                i.YgoCardId == card.YgoProId &&
                i.ImageId == card.ImageId)
            .Select(i => i.ImageUrl)
            .FirstOrDefaultAsync();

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

            return RedirectToAction(nameof(MyCards));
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

                return RedirectToAction(nameof(MyCards));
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

    [Authorize]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid? cardentryid)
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

        var userGuid = card.UserAccountId;

        // Verify ownership before deleting
        if (!IsCardOwner(card))
        {
            return Forbid();
        }

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();

        // Log successful deletion
        await _entryLogger.AddEntryAsync(
            userGuid,
            "Deleted a card : " + cardentryid
        );

        return RedirectToAction(nameof(MyCards));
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

    // Read-only response: existing card fields plus the catalogue name.
    private IQueryable<CardApiResponse> WithCardNames(IQueryable<Card> cards)
    {
        return cards.AsNoTracking().Select(c => new CardApiResponse
        {
            CardEntryId = c.CardEntryId,
            UserAccountId = c.UserAccountId,
            CardTableId = c.CardTableId,
            CardRarityId = c.CardRarityId,
            CardQualityId = c.CardQualityId,
            CardQuantity = c.CardQuantity,
            YgoProId = c.YgoProId,
            ImageId = c.ImageId,
            SetCode = c.SetCode,
            CardName = _context.YgoProCards
                .Where(y => y.Id == c.YgoProId)
                .Select(y => y.Name)
                .FirstOrDefault() ?? "Unknown Card"
        });
    }

    // GET: api/CardsAPI
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CardApiResponse>>> GetCard()
    {
        return await WithCardNames(_context.Cards).ToListAsync();
    }

    // GET: api/CardsAPI/{cardentryid}
    [HttpGet("{cardentryid}")]
    public async Task<ActionResult<CardApiResponse>> GetCard(System.Guid cardentryid)
    {
        var card = await WithCardNames(_context.Cards)
            .FirstOrDefaultAsync(c => c.CardEntryId == cardentryid);

        if (card == null)
        {
            return NotFound();
        }

        return card;
    }

    // GET: api/CardsAPI/SearchCards?searchString=dragon
    [HttpGet("SearchCards")]
    public async Task<ActionResult<IEnumerable<YgoProCard>>> SearchCards(
        string searchString)
    {
        searchString = searchString?.Trim() ?? "";

        if (searchString.Length < 3)
        {
            return BadRequest(
                "Search string must contain at least 3 characters."
            );
        }

        var cards = await _context.YgoProCards
            .AsNoTracking()
            .Where(card => card.Name.Contains(searchString))
            .OrderBy(card => card.Name)
            .ToListAsync();

        return Ok(cards);
    }

    // GET: api/CardsAPI/GetCardImages/149694341
    [HttpGet("GetCardImages/{ygoCardId:int}")]
    public async Task<ActionResult<IEnumerable<YgoProImage>>> GetCardImages(
        int ygoCardId)
    {
        var images = await _context.YgoProImages
            .AsNoTracking()
            .Where(image => image.YgoCardId == ygoCardId)
            .ToListAsync();

        return Ok(images);
    }

    // POST: api/CardsAPI/GetCardSets
    [HttpPost("GetCardSets")]
    public async Task<ActionResult<Set[]>> GetCardSets(
        [FromBody] string[] setCodes)
    {
        if (setCodes == null || setCodes.Length == 0)
        {
            return BadRequest("At least one set code must be provided.");
        }

        var sets = await _context.Sets
            .AsNoTracking()
            .Where(set => setCodes.Contains(set.SetCode))
            .OrderBy(set => set.SetName)
            .ToArrayAsync();

        return Ok(sets);
    }

    // GET: api/CardsAPI/GetCardById/149694341
    [HttpGet("GetCardById/{ygoCardId:int}")]
    public async Task<ActionResult<YgoProCard>> GetCardById(
        int ygoCardId)
    {
        var card = await _context.YgoProCards
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == ygoCardId);

        if (card == null)
        {
            return NotFound();
        }

        return Ok(card);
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
    public async Task<ActionResult<CardApiResponse>> PostCard(Card card)
    {
        _context.Cards.Add(card);
        await _context.SaveChangesAsync();

        var response = await WithCardNames(_context.Cards)
            .FirstAsync(c => c.CardEntryId == card.CardEntryId);

        return CreatedAtAction(nameof(GetCard),
            new { cardentryid = card.CardEntryId }, response);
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


// DTO for collection-card API responses. This is not an EF Core entity.
public class CardApiResponse
{
    public Guid CardEntryId { get; set; }
    public Guid UserAccountId { get; set; }
    public int CardTableId { get; set; }
    public int CardRarityId { get; set; }
    public int CardQualityId { get; set; }
    public int CardQuantity { get; set; }
    public long YgoProId { get; set; }
    public int ImageId { get; set; }
    public string? SetCode { get; set; }
    public string CardName { get; set; } = "Unknown Card";
}
