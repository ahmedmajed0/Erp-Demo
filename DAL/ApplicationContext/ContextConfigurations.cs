using Common.Enumerations.Identity;
using DAL.Contracts.Repositories;
using Domains.Entities;
using Domains.Enums;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.ApplicationContext
{
    public class ContextConfigurations
    {
        private static readonly string seedAdminEmail = "admin@gmail.com";

        public static async Task SeedDataAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            await SeedSystemDataAsync(context);
            await SeedUserAsync(userManager);
            await SeedRolesAsync(roleManager);
            //await GenerateMarketingTree(context);
            //await SeedMarketerAsync(userManager,marketerService);
            // await SeedSettingsAsync(context);
            // await SeedPagesAsync(context);
        }

        private static async Task SeedSystemDataAsync(ApplicationDbContext context)
        {
            // Create Country
            var country = new TbCountry
            {
                Id = Guid.NewGuid(),
                NameAr = "مصر",
                NameEn = "Egypt",
                CreatedBy = Guid.Empty,
                CreatedDateUtc = DateTime.UtcNow,
                IsDeleted = false,
            };
            context.TbCountries.Add(country);
            await context.SaveChangesAsync();

        }



        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            // Ensure roles exist
            if (!await roleManager.RoleExistsAsync(RoleType.Admin))
            {
                await roleManager.CreateAsync(new IdentityRole(RoleType.Admin));
            }

            if (!await roleManager.RoleExistsAsync(RoleType.ClientUser))
            {
                await roleManager.CreateAsync(new IdentityRole(RoleType.ClientUser));
            }

            if (!await roleManager.RoleExistsAsync(RoleType.Client))
            {
                await roleManager.CreateAsync(new IdentityRole(RoleType.Client));
            }
        }

        private static async Task SeedUserAsync(UserManager<ApplicationUser> userManager)
        {
            // Ensure admin user exists
            var adminEmail = seedAdminEmail;
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var id = Guid.NewGuid().ToString();
                adminUser = new ApplicationUser
                {
                    Id = id,
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "Eladmin",
                    PhoneNumber = "1234560",
                    PhoneCode = "+20",
                    CreatedBy = Guid.Empty,
                    CreatedDateUtc = DateTime.UtcNow,
                    LastLoginDate = DateTime.UtcNow,
                    UserState = UserStateType.Active
                };
                var result = await userManager.CreateAsync(adminUser, "admin123456");
                await userManager.AddToRoleAsync(adminUser, RoleType.Admin);
            }
        }

    }
}
