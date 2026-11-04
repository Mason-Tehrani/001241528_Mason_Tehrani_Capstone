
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

    // Constructor name must match SetsController
    public SetsController(
        ApplicationDbContext context,
        IHttpClientFactory httpClientFactory,
        EntryLogger entryLogger)
    {
        _context = context;
        _httpClient = httpClientFactory.CreateClient();
        _entryLogger = entryLogger;
    }

    // Everyone can view sets
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Set.ToListAsync());
    }

    // Only admins can import sets
    [HttpPost("Sets/Import")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import()
    {
        // Get logged-in user's ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out Guid userGuid))
            return Forbid();

        // Call API
        var api = new YgoProAPIController(_httpClient);
        var result = await api.SetList();

        // Validate API response
        if (result.Result is not OkObjectResult okResult ||
            okResult.Value is not List<SetListDto> setList)
        {
            return BadRequest("Failed to retrieve sets from API.");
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
