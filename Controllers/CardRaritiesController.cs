
using _001241528_Mason_Tehrani_Capstone.Controllers;
using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class CardRaritiesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly EntryLogger _entryLogger;

    public CardRaritiesController(
        ApplicationDbContext context,
        IHttpClientFactory httpClientFactory,
        EntryLogger entryLogger)
    {
        _context = context;
        _httpClient = httpClientFactory.CreateClient();
        _entryLogger = entryLogger;
    }

    // Everyone can view, search and sort card rarities
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index(
        string searchString = "",
        string sortDirection = "asc",
        int page = 1)
    {
        const int pageSize = 20;

        searchString = searchString?.Trim() ?? "";

        // Validate sorting direction
        if (sortDirection != "desc")
        {
            sortDirection = "asc";
        }

        // Create database query
        IQueryable<CardRarity> query =
            _context.CardRarities.AsNoTracking();

        // Apply backend search filtration
        if (searchString.Length >= 3)
        {
            query = query.Where(r =>
                r.RarityName.Contains(searchString));
        }
        else if (searchString.Length > 0)
        {
            ViewBag.SearchError =
                "Search must contain at least 3 characters.";
        }

        // Count matching records
        int totalItems = await query.CountAsync();

        // Calculate total pages
        int totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize);

        // Validate requested page
        page = Math.Clamp(
            page, 1, Math.Max(1, totalPages));

        // Apply backend sorting
        query = sortDirection == "desc"
            ? query.OrderByDescending(r => r.RarityName)
            : query.OrderBy(r => r.RarityName);

        // Apply backend pagination
        var rarities = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Preserve search and sorting parameters
        ViewBag.SearchString = searchString;
        ViewBag.SortDirection = sortDirection;

        // Pagination information
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;

        return View(rarities);
    }

    // Only admins can import card rarities
    [HttpPost("CardRarities/Import")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import()
    {
        // Call API
        var api = new YgoProAPIController(
            _httpClient,
            _context,
            _entryLogger
        );
        var result = await api.RarityList();

        if (result.Result is not OkObjectResult okResult ||
            okResult.Value is not List<string> rarityList)
        {
            return BadRequest(
                "Failed to retrieve rarities from API.");
        }

        // Retrieve existing rarity names
        var existingRarities = (await _context.CardRarities
            .Select(r => r.RarityName)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Find rarities that do not already exist
        var newRarities = rarityList
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(r => !existingRarities.Contains(r))
            .Select(r => new CardRarity
            {
                RarityName = r
            })
            .ToList();

        // Insert new rarities
        if (newRarities.Count > 0)
        {
            _context.CardRarities.AddRange(newRarities);
            await _context.SaveChangesAsync();
        }

        // Get the currently logged-in user's ID
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        // Convert string to Guid
        if (!Guid.TryParse(userId, out Guid userGuid))
        {
            return Forbid();
        }

        await _entryLogger.AddEntryAsync(
            userGuid,
            "updated the rarity list and added " +
            newRarities.Count + " new rarities."
        );

        return Ok(new
        {
            TotalFromApi = rarityList.Count,
            Added = newRarities.Count,
            Skipped = rarityList.Count - newRarities.Count,
            Message = "Card rarity import completed successfully."
        });
    }
}
