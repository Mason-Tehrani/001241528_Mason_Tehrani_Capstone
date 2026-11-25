using _001241528_Mason_Tehrani_Capstone.Controllers;
using _001241528_Mason_Tehrani_Capstone.Models;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _001241528_Mason_Tehrani_Capstone.Data
{
    public class SeedData
    {
        /**
         * Seed the database with roles and users
         * @param serviceProvider The service provider to get the required services
         * @return 0 if successful, otherwise an error code
         */
        public static async Task<int> SeedUsersAndRoles(IServiceProvider serviceProvider)
        {
            // create the database if it doesn't exist
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            context.Database.Migrate();

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Check if roles already exist and exit if there are
            if (roleManager.Roles.Count() > 0)
                return 1;  // should log an error message here

            // Seed roles
            int result = await SeedRoles(roleManager);
            if (result != 0)
                return 2;  // should log an error message here

            // Check if users already exist and exit if there are
            if (userManager.Users.Count() > 0)
                return 3;  // should log an error message here

            // Seed users
            result = await SeedUsers(userManager);
            if (result != 0)
                return 4;  // should log an error message here

            return 0;
        }

        public static async Task<int> SeedRarityAndQuality(
     IServiceProvider serviceProvider)
        {
            var context = serviceProvider
                .GetRequiredService<ApplicationDbContext>();

            var entryLogger = serviceProvider
                .GetRequiredService<EntryLogger>();

            using var httpClient = new HttpClient();

            httpClient.Timeout = TimeSpan.FromMinutes(5);

            var api = new YgoProAPIController(
                httpClient,
                context,
                entryLogger
            );

            await context.Database.MigrateAsync();

            int result;

            // Seed Card Qualities
            if (!await context.CardQualities.AnyAsync())
            {
                result = await SeedCardQualities(context);

                if (result != 0)
                    return 6;
            }

            // Seed Card Rarities
            if (!await context.CardRarities.AnyAsync())
            {
                result = await SeedCardRarities(context, api);

                if (result != 0)
                    return 8;
            }

            // Seed Sets
            if (!await context.Sets.AnyAsync())
            {
                result = await SeedSets(context, api);

                if (result != 0)
                    return 10;
            }

            // Seed Cards and Images
            result = await SeedYgoProCards(context, api);

            if (result != 0)
                return 11;

            return 0;
        }

        /**
         * Seed the database with the roles "Admin" and "Collector"
         * @param roleManager The RoleManager service to manage roles
         * @return 0 if successful, otherwise an error code
         */
        private static async Task<int> SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            // Create Admin Role
            var result = await roleManager.CreateAsync(new IdentityRole("Collector"));
            if (!result.Succeeded)
                return 1;  // should log an error message here

            // Create Member Role
            result = await roleManager.CreateAsync(new IdentityRole("Admin"));
            if (!result.Succeeded)
                return 2;  // should log an error message here

            return 0;
        }
        /**
         * Seed the database with an admin and collector account
         * @param userManager The UserManager service to manage user accounts
         * @return 0 if successful, otherwise an error code
         */
        private static async Task<int> SeedUsers(UserManager<ApplicationUser> userManager)
        {

            // seed an admin account
            string adminEmail = "CCC_Admin@mohawkcollege.ca";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    CreationDate = DateTime.Today,
                    LastUpdateDate = DateTime.Today
                };

                var result =
                    await userManager.CreateAsync(adminUser, "Password!1");

                if (!result.Succeeded)
                    return 1;  // should log an error message here

                // Assign user to Admin role
                result = await userManager.AddToRoleAsync(adminUser, "Admin");
                if (!result.Succeeded)
                    return 2;  // should log an error message here
            }

            // create a collector account
            string collectorEmail = "CCC_Collector@mohawkcollege.ca";

            if (await userManager.FindByEmailAsync(collectorEmail) == null)
            {
                var collector = new ApplicationUser
                {
                    UserName = collectorEmail,
                    Email = collectorEmail,
                    EmailConfirmed = true,
                    CreationDate = DateTime.Today,
                    LastUpdateDate = DateTime.Today
                };

                var result =
                    await userManager.CreateAsync(collector, "Password!1");

                if (!result.Succeeded)
                    return 3;  // should log an error message here

                // Assign user to collector role
                result = await userManager.AddToRoleAsync(collector, "Collector");
                if (!result.Succeeded)
                    return 4;  // should log an error message here

            }

            return 0;
        }

        private static async Task<int> SeedCardQualities(ApplicationDbContext context)
        {
            // Check if card qualities already exist and exit if there are
            if (context.CardQualities.Count() > 0)
                return 1;  // should log an error message here
            // Seed card qualities
            var qualities = new List<CardQuality>
            {
                new CardQuality { QualityName = "Mint" },
                new CardQuality { QualityName = "Near Mint" },
                new CardQuality { QualityName = "Lightly Played" },
                new CardQuality { QualityName = "Moderately Played" },
                new CardQuality { QualityName = "Heavily Played" },
                new CardQuality { QualityName = "Damaged" },
                new CardQuality { QualityName = "Graded" },
                new CardQuality { QualityName = "PSA 10 Equivalent" },
                new CardQuality { QualityName = "PSA 9 Equivalent" },
                new CardQuality { QualityName = "PSA 8 Equivalent" },
                new CardQuality { QualityName = "PSA 7 Equivalent" },
                new CardQuality { QualityName = "PSA 6 Equivalent" },
                new CardQuality { QualityName = "PSA 5 Equivalent" },
                new CardQuality { QualityName = "PSA 4 Equivalent" },
                new CardQuality { QualityName = "PSA 3 Equivalent" },
                new CardQuality { QualityName = "PSA 2 Equivalent" },
                new CardQuality { QualityName = "PSA 1 Equivalent" }
            };
            context.CardQualities.AddRange(qualities);
            await context.SaveChangesAsync();
            return 0;
        }

        private static async Task<int> SeedCardRarities( ApplicationDbContext context,YgoProAPIController api)
        {
            if (await context.CardRarities.AnyAsync())
                return 1;

            // Call your existing function
            var result = await api.RarityList();

            // Extract the list from the controller response
            if (result.Result is not OkObjectResult okResult ||
                okResult.Value is not List<string> rarityList)
            {
                return 1;
            }

            var rarities = rarityList
                .Select(rarity => new CardRarity
                {
                    RarityName = rarity
                })
                .ToList();

            context.CardRarities.AddRange(rarities);

            await context.SaveChangesAsync();

            return 0;
        }

        private static async Task<int> SeedSets(
            ApplicationDbContext context,
            YgoProAPIController api)
        {
            if (await context.Sets.AnyAsync())
                return 1;

            // Call your existing API function
            var result = await api.SetList();

            // Extract the list from the controller response
            if (result.Result is not OkObjectResult okResult ||
                okResult.Value is not List<SetListDto> setList)
            {
                return 1;
            }

            var sets = setList
                .Select(set => new Set
                {
                    CardEntryId = Guid.NewGuid(),
                    SetName = set.SetName,
                    SetCode = set.SetCode
                })
                .ToList();

            context.Sets.AddRange(sets);

            await context.SaveChangesAsync();

            return 0;
        }

        private static async Task<int> SeedYgoProCards(
    ApplicationDbContext context,
    YgoProAPIController api)
        {
            // Check if both tables already contain records
            if (await context.YgoProCards.AnyAsync() &&
                await context.YgoProImages.AnyAsync())
            {
                return 0;
            }

            // Call existing API function
            var result = await api.ImportCards();

            // Extract the result from the controller response
            if (result.Result is not OkObjectResult okResult ||
                okResult.Value is not CardImportResult importResult)
            {
                return 1;
            }

            Console.WriteLine(
                $"Seeded {importResult.CardsAdded} cards.");

            Console.WriteLine(
                $"Seeded {importResult.ImagesAdded} card images.");

            return 0;
        }


    }

}
