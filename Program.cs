using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Helper_Methods;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Security.Claims;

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

            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();

            //needed for YGOPRO API calls
            builder.Services.AddHttpClient();

            //allow me to use the folder made more misc methods
            builder.Services.AddScoped<EntryLogger>();
            builder.Services.AddScoped<ErrorLogger>();

            // Add rate limiting
            builder.Services.AddCustomRateLimiting();

            var app = builder.Build();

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
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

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
