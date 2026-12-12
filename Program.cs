using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Helper_Methods;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.RateLimiting;
using static System.Net.WebRequestMethods;




namespace _001241528_Mason_Tehrani_Capstone
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;

                // Ensure email addresses are unique
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();

            //needed for YGOPRO API calls
            builder.Services.AddHttpClient();

            //allow me to use the folder made more misc methods
            builder.Services.AddScoped<EntryLogger>();
            builder.Services.AddScoped<ErrorLogger>();

            builder.Services.ConfigureRateLimiting(builder.Environment);

            //  Kestrel server identification
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.AddServerHeader = false;
            });

            //  authentication cookie
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });

            //   anti-forgery cookie
            builder.Services.AddAntiforgery(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            //   temporary data cookie
            builder.Services.Configure<CookieTempDataProviderOptions>(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });

            // Configure HTTP Strict Transport Security
            builder.Services.AddHsts(options =>
            {
                options.Preload = false;
                options.IncludeSubDomains = false;

                options.MaxAge = builder.Environment.IsDevelopment()
                    ? TimeSpan.FromMinutes(5)
                    : TimeSpan.FromDays(365);

                // Allow HSTS on localhost during development
                if (builder.Environment.IsDevelopment())
                {
                    options.ExcludedHosts.Clear();
                }
            });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                var originalLoginRedirect =
                    options.Events.OnRedirectToLogin;

                var originalAccessDeniedRedirect =
                    options.Events.OnRedirectToAccessDenied;

                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode =
                            StatusCodes.Status401Unauthorized;

                        return Task.CompletedTask;
                    }

                    return originalLoginRedirect(context);
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode =
                            StatusCodes.Status403Forbidden;

                        return Task.CompletedTask;
                    }

                    return originalAccessDeniedRedirect(context);
                };
            });

            var app = builder.Build();

            // HTTP response security headers
                app.Use(async (context, next) =>
                {
                    // Generate the nonce before Razor renders the response so views can use it.
                    var nonce = Convert.ToBase64String(
                        RandomNumberGenerator.GetBytes(32));
                    context.Items["CspNonce"] = nonce;

                   context.Response.OnStarting(() =>
                   {
                       // Prevent clickjacking
                       context.Response.Headers["X-Frame-Options"] =
                           "DENY";

                       // Prevent MIME-type sniffing
                       context.Response.Headers["X-Content-Type-Options"] =
                           "nosniff";

                       // Restrict information sent to external websites
                       context.Response.Headers["Referrer-Policy"] =
                           "strict-origin-when-cross-origin";

                       // Disable unnecessary browser capabilities
                       context.Response.Headers["Permissions-Policy"] =
                           "camera=(), microphone=(), geolocation=()";

                       // Content Security Policy
                       context.Response.Headers["Content-Security-Policy"] =
                           "default-src 'self'; " +
                           $"script-src 'self' 'nonce-{nonce}'; " +
                           $"style-src 'self' 'nonce-{nonce}'; " +
                           "img-src 'self' https://images.ygoprodeck.com data:; " +
                           "font-src 'self'; " +
                           "connect-src 'self'; " +
                           "object-src 'none'; " +
                           "frame-src 'none'; " +
                           "frame-ancestors 'none'; " +
                           "base-uri 'self'; " +
                           "form-action 'self';";

                       // Remove unnecessary server information
                       context.Response.Headers.Remove("X-Powered-By");
                       context.Response.Headers.Remove("Server");

                       return Task.CompletedTask;
                   });

                   await next();
                });

            using (var scope = app.Services.CreateScope())
            {
                SeedData.SeedUsersAndRoles(scope.ServiceProvider).Wait();
                SeedData.SeedRarityAndQuality(scope.ServiceProvider).Wait();

            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");

            }

            app.UseHsts();
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            //  Prevent caching of dynamic application responses
            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers["Cache-Control"] =
                        "no-store, no-cache, must-revalidate, private";

                    context.Response.Headers["Pragma"] =
                        "no-cache";

                    context.Response.Headers["Expires"] =
                        "0";

                    return Task.CompletedTask;
                });

                await next();
            });

            app.UseRouting();

            app.UseMiddleware<ErrorLoggingMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseRateLimiter();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}
