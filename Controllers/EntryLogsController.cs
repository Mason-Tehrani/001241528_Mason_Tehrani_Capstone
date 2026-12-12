using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


[Authorize]
public class EntryLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EntryLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EntryLogs
    [HttpGet]
    public async Task<IActionResult> Index(
        string sortColumn = "EntryDate",
        string sortDirection = "desc",
        int page = 1,
        string searchString = "",
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        // ==========================================
        // GET CURRENTLY LOGGED-IN USER
        // ==========================================

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!Guid.TryParse(userId, out Guid userGuid))
        {
            return Forbid();
        }

        // ==========================================
        // LOAD CURRENT USER'S ENTRY LOGS
        // ==========================================

        var query = _context.EntryLogs
            .Where(e => e.UserID == userGuid);

        // ==========================================
        // DATE RANGE FILTERING
        // ==========================================

        DateTime today = DateTime.Today;

        if (startDate.HasValue)
        {
            DateTime fromDate = startDate.Value.Date;

            // If no end date is provided, use the start date
            DateTime toDate = endDate.HasValue
                ? endDate.Value.Date
                : fromDate;

            if (fromDate > today || toDate > today)
            {
                ViewBag.DateError =
                    "Dates cannot be in the future.";
            }
            else if (fromDate > toDate)
            {
                ViewBag.DateError =
                    "Start date cannot be after the end date.";
            }
            else
            {
                // Includes single-day and date-range searches
                query = query.Where(e =>
                    e.EntryDate.Date >= fromDate &&
                    e.EntryDate.Date <= toDate
                );
            }
        }
        else if (endDate.HasValue)
        {
            ViewBag.DateError =
                "Please select a start date.";
        }

        // ==========================================
        // EXECUTE DATABASE QUERY
        // ==========================================

        var entryLogs = await query.ToListAsync();

        // ==========================================
        // TEXT SEARCH FILTERING
        // ==========================================

        searchString = searchString?.Trim() ?? "";

        if (searchString.Length >= 3)
        {
            entryLogs = entryLogs.Where(e =>

                e.EntryLogID.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                e.EntryDate.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                (e.description ?? "")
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

        IOrderedEnumerable<EntryLog> sortedEntryLogs =
            sortColumn switch
            {
                "EntryLogID" => descending
                    ? entryLogs.OrderByDescending(e => e.EntryLogID)
                    : entryLogs.OrderBy(e => e.EntryLogID),

                "EntryDate" => descending
                    ? entryLogs.OrderByDescending(e => e.EntryDate)
                    : entryLogs.OrderBy(e => e.EntryDate),

                "description" => descending
                    ? entryLogs.OrderByDescending(e => e.description)
                    : entryLogs.OrderBy(e => e.description),

                _ => entryLogs.OrderByDescending(e => e.EntryDate)
            };

        // ==========================================
        // PAGINATION
        // ==========================================

        const int pageSize = 10;

        int totalItems = entryLogs.Count;

        int totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize
        );

        page = Math.Max(
            1,
            Math.Min(page, Math.Max(1, totalPages))
        );

        var pagedEntryLogs = sortedEntryLogs
            .ThenBy(e => e.EntryLogID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // ==========================================
        // PASS VALUES TO VIEW
        // ==========================================

        ViewBag.CurrentSort = sortColumn;
        ViewBag.SortDirection = sortDirection;
        ViewBag.SearchString = searchString;

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;

        ViewBag.StartDate =
            startDate?.ToString("yyyy-MM-dd") ?? "";

        ViewBag.EndDate =
            endDate?.ToString("yyyy-MM-dd") ?? "";

        ViewBag.Today =
            today.ToString("yyyy-MM-dd");

        return View(pagedEntryLogs);
    }

    // GET: EntryLogs/Details
    [HttpGet]
    public async Task<IActionResult> Details(Guid? entrylogid)
    {
        if (entrylogid == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!Guid.TryParse(userId, out Guid userGuid))
        {
            return Forbid();
        }

        var entrylog = await _context.EntryLogs
            .FirstOrDefaultAsync(e =>
                e.EntryLogID == entrylogid &&
                e.UserID == userGuid
            );

        if (entrylog == null)
        {
            return NotFound();
        }

        return View(entrylog);
    }

    // GET: EntryLogs/AdminEntryLogs
    // this one is for admins only to view all the logs
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminEntryLogs(
        string sortColumn = "EntryDate",
        string sortDirection = "desc",
        int page = 1,
        string searchString = "",
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        // ==========================================
        // LOAD ALL USERS' ENTRY LOGS
        // ==========================================

        var query = _context.EntryLogs
            .AsNoTracking()
            .AsQueryable();

        // ==========================================
        // DATE RANGE FILTERING
        // ==========================================

        DateTime today = DateTime.Today;

        if (startDate.HasValue)
        {
            DateTime fromDate = startDate.Value.Date;

            DateTime toDate = endDate.HasValue
                ? endDate.Value.Date
                : fromDate;

            if (fromDate > today || toDate > today)
            {
                ViewBag.DateError =
                    "Dates cannot be in the future.";
            }
            else if (fromDate > toDate)
            {
                ViewBag.DateError =
                    "Start date cannot be after the end date.";
            }
            else
            {
                query = query.Where(e =>
                    e.EntryDate.Date >= fromDate &&
                    e.EntryDate.Date <= toDate
                );
            }
        }
        else if (endDate.HasValue)
        {
            ViewBag.DateError =
                "Please select a start date.";
        }

        // ==========================================
        // EXECUTE DATABASE QUERY
        // ==========================================

        var entryLogs = await query.ToListAsync();

        // ==========================================
        // TEXT SEARCH FILTERING
        // ==========================================

        searchString = searchString?.Trim() ?? "";

        if (searchString.Length >= 3)
        {
            entryLogs = entryLogs.Where(e =>

                e.EntryLogID.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                e.UserID.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                e.EntryDate.ToString()
                    .Contains(searchString,
                        StringComparison.OrdinalIgnoreCase)

                ||

                (e.description ?? "")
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

        IOrderedEnumerable<EntryLog> sortedEntryLogs =
            sortColumn switch
            {
                "EntryLogID" => descending
                    ? entryLogs.OrderByDescending(e => e.EntryLogID)
                    : entryLogs.OrderBy(e => e.EntryLogID),

                "UserID" => descending
                    ? entryLogs.OrderByDescending(e => e.UserID)
                    : entryLogs.OrderBy(e => e.UserID),

                "EntryDate" => descending
                    ? entryLogs.OrderByDescending(e => e.EntryDate)
                    : entryLogs.OrderBy(e => e.EntryDate),

                "description" => descending
                    ? entryLogs.OrderByDescending(e => e.description)
                    : entryLogs.OrderBy(e => e.description),

                _ => entryLogs.OrderByDescending(e => e.EntryDate)
            };

        // ==========================================
        // PAGINATION
        // ==========================================

        const int pageSize = 10;

        int totalItems = entryLogs.Count;

        int totalPages = (int)Math.Ceiling(
            totalItems / (double)pageSize
        );

        page = Math.Max(
            1,
            Math.Min(page, Math.Max(1, totalPages))
        );

        var pagedEntryLogs = sortedEntryLogs
            .ThenBy(e => e.EntryLogID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // ==========================================
        // PASS VALUES TO VIEW
        // ==========================================

        ViewBag.CurrentSort = sortColumn;
        ViewBag.SortDirection = sortDirection;
        ViewBag.SearchString = searchString;

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;

        ViewBag.StartDate =
            startDate?.ToString("yyyy-MM-dd") ?? "";

        ViewBag.EndDate =
            endDate?.ToString("yyyy-MM-dd") ?? "";

        ViewBag.Today =
            today.ToString("yyyy-MM-dd");

        return View(
            "~/Views/AdminManagement/AdminEntryLogs.cshtml",
            pagedEntryLogs
        );
    }

    // GET: EntryLogs/AdminEntryLogDetails
    // admin only one to view any logs details
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminEntryLogDetails(
        Guid? entrylogid)
    {
        if (entrylogid == null)
        {
            return NotFound();
        }

        var entrylog = await _context.EntryLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.EntryLogID == entrylogid
            );

        if (entrylog == null)
        {
            return NotFound();
        }

        return View(
            "~/Views/AdminManagement/AdminEntryLogDetails.cshtml",
            entrylog
        );
    }
}