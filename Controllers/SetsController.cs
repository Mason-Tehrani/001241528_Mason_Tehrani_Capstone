
using _001241528_Mason_Tehrani_Capstone.Controllers;
using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class SetsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly EntryLogger _entryLogger;

    public SetsController(
        ApplicationDbContext context,
        IHttpClientFactory httpClientFactory,
        EntryLogger entryLogger)
    {
        _context = context;
        _httpClient = httpClientFactory.CreateClient();
        _entryLogger = entryLogger;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index(
     string search = "",
     string sort = "SetName",
     string sortDirection = "asc",
     int page = 1)
    {
        const int pageSize = 100;

        search = search?.Trim() ?? "";

        // Validate sorting parameters
        if (sort != "SetName" && sort != "SetCode")
        {
            sort = "SetName";
        }

        if (sortDirection != "desc")
        {
            sortDirection = "asc";
        }

        // Create database query
        IQueryable<Set> query = _context.Set.AsNoTracking();

        // Apply search filtration
        if (search.Length >= 3)
        {
            query = query.Where(s =>
                s.SetName.Contains(search) ||
                s.SetCode.Contains(search));
        }
        else if (search.Length > 0)
        {
            ViewBag.SearchError =
                "Search must contain at least 3 characters.";
        }

        // Count matching records before pagination
        int totalItems = await query.CountAsync();

        int totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize);

        // Validate requested page
        page = Math.Clamp(page, 1, Math.Max(1, totalPages));

        // Apply sorting
        switch (sort)
        {
            case "SetCode":
                query = sortDirection == "desc"
                    ? query.OrderByDescending(s => s.SetCode)
                           .ThenBy(s => s.CardEntryId)
                    : query.OrderBy(s => s.SetCode)
                           .ThenBy(s => s.CardEntryId);
                break;

            case "SetName":
            default:
                query = sortDirection == "desc"
                    ? query.OrderByDescending(s => s.SetName)
                           .ThenBy(s => s.CardEntryId)
                    : query.OrderBy(s => s.SetName)
                           .ThenBy(s => s.CardEntryId);
                break;
        }

        // Apply pagination at the database level
        var sets = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Preserve search and sorting parameters
        ViewBag.Search = search;
        ViewBag.CurrentSort = sort;
        ViewBag.SortDirection = sortDirection;

        // Pagination information
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;

        return View(sets);
    }

    // Only admins can import sets
    [HttpPost("Sets/Import")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import()
    {
        // Get logged-in user's ID
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out Guid userGuid))
            return Forbid();

        // Call API
        var api = new YgoProAPIController(
                _httpClient,
                _context,
                _entryLogger
            );
        var result = await api.SetList();

        // Validate API response
        if (result.Result is not OkObjectResult okResult ||
            okResult.Value is not List<SetListDto> setList)
        {
            return BadRequest(
                "Failed to retrieve sets from API.");
        }

        // Get existing set codes
        var existingCodes = (await _context.Set
            .Select(s => s.SetCode)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Find sets that do not already exist
        var newSets = setList
            .Where(s =>
                !string.IsNullOrWhiteSpace(s.SetName) &&
                !string.IsNullOrWhiteSpace(s.SetCode))
            .DistinctBy(
                s => s.SetCode,
                StringComparer.OrdinalIgnoreCase)
            .Where(s => !existingCodes.Contains(s.SetCode))
            .Select(s => new Set
            {
                CardEntryId = Guid.NewGuid(),
                SetName = s.SetName,
                SetCode = s.SetCode
            })
            .ToList();

        // Insert new sets
        if (newSets.Count > 0)
        {
            _context.Set.AddRange(newSets);
            await _context.SaveChangesAsync();
        }

        // Create log entry
        await _entryLogger.AddEntryAsync(
            userGuid,
            $"Imported {newSets.Count} new sets from the API."
        );

        return Ok(new
        {
            TotalFromApi = setList.Count,
            Added = newSets.Count,
            Skipped = setList.Count - newSets.Count,
            Message = "Set import completed successfully."
        });
    }
}
