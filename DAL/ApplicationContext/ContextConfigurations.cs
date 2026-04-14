using Common.Enumerations.Identity;
using Common.Enumerations.User;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;

namespace DAL.ApplicationContext
{
    public class ContextConfigurations
    {
        private static readonly string seedAdminEmail = "test@test.com";

        public static async Task SeedDataAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            await SeedSystemDataAsync(context);
            await SeedRolesAsync(roleManager);
            await SeedUserAsync(userManager);
            await SeedClaimsForAdminAsync(roleManager);

        }

        private static async Task SeedSystemDataAsync(ApplicationDbContext context)
        {
            // Seed any other system data here, such as cities and countries, etc.

        }

        private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            // Ensure roles exist
            if (!await roleManager.RoleExistsAsync(RoleType.SystemAdmin))
            {
                await roleManager.CreateAsync(new ApplicationRole {Name =  RoleType.SystemAdmin });
            }

        }

        private static async Task SeedClaimsForAdminAsync(RoleManager<ApplicationRole> roleManager)
        {
            var adminRole = await roleManager.FindByNameAsync(RoleType.SystemAdmin.ToString());
            await AddAdminPermissionsClaimsAsync(roleManager, adminRole);
        }


        private static async Task AddAdminPermissionsClaimsAsync(RoleManager<ApplicationRole> roleManager, ApplicationRole role)
        {
            //Logic here For adding the permissions claims to the admin role, you can loop through all permissions and add them as claims to the role
        }

        private static async Task SeedUserAsync(UserManager<ApplicationUser> userManager)
        {
            // Ensure admin user exists
            var adminEmail = seedAdminEmail;
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var id = Guid.NewGuid();
                adminUser = new ApplicationUser
                {
                    Id = id,
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "test",
                    LastName = "test",
                    PhoneNumber = "000",
                    CreatedBy = Guid.Empty,
                    CreatedDateUtc = DateTime.UtcNow,
                    LastLoginDate = DateTime.UtcNow,
                    UserState = UserStateType.Active
                };
                var result = await userManager.CreateAsync(adminUser, "testdemo");
                await userManager.AddToRoleAsync(adminUser, RoleType.SystemAdmin);
            }
        }

    }
}
