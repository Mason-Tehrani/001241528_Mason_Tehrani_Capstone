using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;


[Authorize(Roles = "Admin")]
public class ErrorLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ErrorLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /ErrorLogs
    public async Task<IActionResult> Index(
        string sortColumn = "EntryDate",
        string sortDirection = "desc",
        int page = 1,
        string? searchString = null,
        string? startDate = null,
        string? endDate = null)
    {
        const int pageSize = 10;
        searchString = searchString?.Trim() ?? "";
        sortDirection = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase)
            ? "asc" : "desc";

        string[] allowedColumns = { "Message", "EntryDate", "ErrorCode", "ErrorMsg" };
        if (!allowedColumns.Contains(sortColumn))
            sortColumn = "EntryDate";

        ViewBag.CurrentSort = sortColumn;
        ViewBag.SortDirection = sortDirection;
        ViewBag.SearchString = searchString;
        ViewBag.StartDate = startDate ?? "";
        ViewBag.EndDate = endDate ?? "";
        ViewBag.Today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        ViewBag.PageSize = pageSize;

        IQueryable<ErrorLog> query = _context.ErrorLogs.AsNoTracking();

        // Search across the visible text columns and error code.
        // SQL Server's EF Core provider translates these string operations.
        if (searchString.Length >= 3)
        {
            query = query.Where(e =>
                (e.Message != null && e.Message.Contains(searchString)) ||
                (e.ErrorMsg != null && e.ErrorMsg.Contains(searchString)) ||
                e.ErrorCode.ToString()!.Contains(searchString));
        }
        else if (searchString.Length > 0)
        {
            ViewBag.SearchError = "Enter at least 3 characters to search.";
            query = query.Where(e => false);
        }

        // The date filters represent UTC calendar dates, independent of the
        // browser-local display toggle. The ending boundary is exclusive.
        bool hasStart = !string.IsNullOrWhiteSpace(startDate);
        bool hasEnd = !string.IsNullOrWhiteSpace(endDate);
        bool validStart = !hasStart || DateOnly.TryParseExact(
            startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _);
        bool validEnd = !hasEnd || DateOnly.TryParseExact(
            endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _);

        if (!validStart || !validEnd || (hasEnd && !hasStart))
        {
            ViewBag.DateError = "Enter a valid start date; an end date requires a start date.";
            query = query.Where(e => false);
        }
        else if (hasStart)
        {
            var start = DateOnly.ParseExact(startDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var end = hasEnd
                ? DateOnly.ParseExact(endDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture)
                : start;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (end < start || start > today || end > today)
            {
                ViewBag.DateError = "Dates must be in order and cannot be in the future (UTC).";
                query = query.Where(e => false);
            }
            else
            {
                var startUtc = new DateTimeOffset(start.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
                // An exclusive end boundary works for any timestamp precision.
                var endExclusiveUtc = new DateTimeOffset(
                    end.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
                query = query.Where(e =>
                    e.EntryDate >= startUtc && e.EntryDate < endExclusiveUtc);
            }
        }

        int totalItems = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        page = Math.Clamp(page, 1, Math.Max(1, totalPages));
        bool ascending = sortDirection == "asc";

        // Stable secondary sort prevents records with equal values from moving pages.
        IOrderedQueryable<ErrorLog> sorted = sortColumn switch
        {
            "Message" => ascending
                ? query.OrderBy(e => e.Message)
                : query.OrderByDescending(e => e.Message),
            "ErrorCode" => ascending
                ? query.OrderBy(e => e.ErrorCode)
                : query.OrderByDescending(e => e.ErrorCode),
            "ErrorMsg" => ascending
                ? query.OrderBy(e => e.ErrorMsg)
                : query.OrderByDescending(e => e.ErrorMsg),
            _ => ascending
                ? query.OrderBy(e => e.EntryDate)
                : query.OrderByDescending(e => e.EntryDate)
        };

        var logs = await sorted.ThenBy(e => e.ErrorId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        return View(logs);
    }

    // GET: /ErrorLogs/Details?errorid=<guid>
    public async Task<IActionResult> Details(Guid? errorid)
    {
        if (errorid == null)
            return NotFound();

        var errorLog = await _context.ErrorLogs.AsNoTracking()
            .FirstOrDefaultAsync(e => e.ErrorId == errorid.Value);
        return errorLog == null ? NotFound() : View(errorLog);
    }
}
