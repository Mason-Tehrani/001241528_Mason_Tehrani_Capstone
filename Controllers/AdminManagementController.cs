using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace _001241528_Mason_Tehrani_Capstone.Controllers
{
    public class AdminManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminManagementController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // ADMIN MANAGEMENT NAVIGATION
        // ==========================================

        [HttpGet("/admin-management-nav")]
        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated != true ||
                !User.IsInRole("Admin"))
            {
                return Redirect("/Home/Privacy");
            }

            return View();
        }

        [HttpGet("/api/admin/users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await LoadUsersAsync();

            return Ok(users.OrderBy(u => u.UserName));
        }

        [NonAction]
        private async Task<List<UserAdminViewModel>> LoadUsersAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .Select(u => new UserAdminViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName ?? "",
                    Email = u.Email ?? "",
                    TwoFactorEnabled = u.TwoFactorEnabled,
                    LockoutEnabled = u.LockoutEnabled,
                    CreationDate = u.CreationDate,
                    LastUpdateDate = u.LastUpdateDate,

                    Roles = (
                        from userRole in _context.UserRoles

                        join role in _context.Roles
                            on userRole.RoleId equals role.Id

                        where userRole.UserId == u.Id

                        select role.Name ?? ""
                    ).ToList()
                })
                .ToListAsync();
        }

        [HttpGet("/admin-management-nav/users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserAdmin(
    string sortColumn = "UserName",
    string sortDirection = "asc",
    int page = 1,
    string searchString = "")
        {
            // ==========================================
            // LOAD ALL USERS
            // ==========================================

            var users = await LoadUsersAsync();

            // ==========================================
            // SEARCH FILTERING
            // ==========================================

            searchString = searchString?.Trim() ?? "";

            if (searchString.Length >= 3)
            {
                users = users.Where(u =>

                    u.Id.Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    u.UserName.Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    u.Email.Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    u.RoleName.Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    u.TwoFactorEnabled.ToString().Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    u.LockoutEnabled.ToString().Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    (u.CreationDate?.ToString() ?? "").Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    (u.LastUpdateDate?.ToString() ?? "").Contains(
                        searchString,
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

            IOrderedEnumerable<UserAdminViewModel> sortedUsers =
                sortColumn switch
                {
                    "Id" => descending
                        ? users.OrderByDescending(u => u.Id)
                        : users.OrderBy(u => u.Id),

                    "UserName" => descending
                        ? users.OrderByDescending(u => u.UserName)
                        : users.OrderBy(u => u.UserName),

                    "Email" => descending
                        ? users.OrderByDescending(u => u.Email)
                        : users.OrderBy(u => u.Email),

                    "TwoFactorEnabled" => descending
                        ? users.OrderByDescending(u => u.TwoFactorEnabled)
                        : users.OrderBy(u => u.TwoFactorEnabled),

                    "LockoutEnabled" => descending
                        ? users.OrderByDescending(u => u.LockoutEnabled)
                        : users.OrderBy(u => u.LockoutEnabled),

                    "CreationDate" => descending
                        ? users.OrderByDescending(u => u.CreationDate)
                        : users.OrderBy(u => u.CreationDate),

                    "LastUpdateDate" => descending
                        ? users.OrderByDescending(u => u.LastUpdateDate)
                        : users.OrderBy(u => u.LastUpdateDate),

                    "RoleName" => descending
                        ? users.OrderByDescending(u => u.RoleName)
                        : users.OrderBy(u => u.RoleName),

                    _ => users.OrderBy(u => u.UserName)
                };

            // ==========================================
            // PAGINATION
            // ==========================================

            const int pageSize = 10;

            int totalItems = users.Count;

            int totalPages = (int)Math.Ceiling(
                totalItems / (double)pageSize
            );

            page = Math.Max(
                1,
                Math.Min(page, Math.Max(1, totalPages))
            );

            var pagedUsers = sortedUsers
                .ThenBy(u => u.Id)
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

            return View(
                "~/Views/AdminManagement/UserAdmin.cshtml",
                pagedUsers
            );
        }

        [HttpPost("/api/admin/users/role")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(
    [FromForm] string userId,
    [FromForm] bool? isAdmin)
        {
            // ==========================================
            // VALIDATE REQUEST
            // ==========================================

            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(userId) ||
                !isAdmin.HasValue)
            {
                return BadRequest(new
                {
                    message = "A valid user ID and role are required."
                });
            }

            // ==========================================
            // PREVENT SELF-DEMOTION
            // ==========================================

            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (string.Equals(
                currentUserId,
                userId,
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "You cannot modify your own role."
                });
            }

            // ==========================================
            // FIND TARGET USER
            // ==========================================

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return await ChangeUserRoleAsync(user, isAdmin.Value);
        }

        [NonAction]
        private async Task<IActionResult> ChangeUserRoleAsync<TUser>(
    TUser user,
    bool isAdmin)
    where TUser : class
        {
            // Uses the Identity user type configured in your project
            var userManager = HttpContext.RequestServices
                .GetRequiredService<UserManager<TUser>>();

            string newRole = isAdmin
                ? "Admin"
                : "Collector";

            // ==========================================
            // VALIDATE TARGET ROLE
            // ==========================================

            bool roleExists = await _context.Roles
                .AnyAsync(r => r.Name == newRole);

            if (!roleExists)
            {
                return BadRequest(new
                {
                    message = $"The {newRole} role does not exist."
                });
            }

            // ==========================================
            // GET EXISTING ROLES
            // ==========================================

            var currentRoles = await userManager.GetRolesAsync(user);

            var rolesToRemove = currentRoles
                .Where(r => !string.Equals(
                    r,
                    newRole,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            // ==========================================
            // UPDATE USER ROLE
            // ==========================================

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                if (rolesToRemove.Count > 0)
                {
                    var removeResult = await userManager
                        .RemoveFromRolesAsync(user, rolesToRemove);

                    if (!removeResult.Succeeded)
                    {
                        await transaction.RollbackAsync();

                        return BadRequest(new
                        {
                            message = "Failed to remove existing roles.",

                            errors = removeResult.Errors
                                .Select(e => e.Description)
                        });
                    }
                }

                if (!currentRoles.Contains(
                    newRole,
                    StringComparer.OrdinalIgnoreCase))
                {
                    var addResult = await userManager
                        .AddToRoleAsync(user, newRole);

                    if (!addResult.Succeeded)
                    {
                        await transaction.RollbackAsync();

                        return BadRequest(new
                        {
                            message = "Failed to assign the new role.",

                            errors = addResult.Errors
                                .Select(e => e.Description)
                        });
                    }
                }

                // ==========================================
                // INVALIDATE EXISTING AUTHENTICATION SESSION
                // ==========================================

                var stampResult = await userManager
                    .UpdateSecurityStampAsync(user);

                if (!stampResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return BadRequest(new
                    {
                        message = "Failed to update security stamp."
                    });
                }

                await transaction.CommitAsync();

                // ==========================================
                // RETURN SUCCESS RESPONSE
                // ==========================================

                string userId = await userManager.GetUserIdAsync(user);

                string? userName =
                    await userManager.GetUserNameAsync(user);

                return Ok(new
                {
                    userId = userId,
                    userName = userName,
                    role = newRole,
                    isAdmin = isAdmin,

                    message = $"{userName} is now assigned " +
                              $"to the {newRole} role."
                });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    message = "An error occurred while updating the user role."
                });
            }
        }


    }
}