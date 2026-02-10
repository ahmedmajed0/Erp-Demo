using Common.Enumerations.Identity;
using Common.Enumerations.Permissions;
using DAL.Contracts.Repositories;
using Domains.Entities;
using Domains.Enums;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.GeneralModels.Permissions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Security.Claims;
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
            RoleManager<ApplicationRole> roleManager)
        {
            await SeedSystemDataAsync(context);
            await SeedRolesAsync(roleManager);
            await SeedUserAsync(userManager);
            await SeedClaimsForAdminAsync(roleManager);
            await SeedClaimsForTenantAsync(roleManager);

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

        private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            // Ensure roles exist
            if (!await roleManager.RoleExistsAsync(RoleType.SystemAdmin))
            {
                await roleManager.CreateAsync(new ApplicationRole {Name =  RoleType.SystemAdmin });
            }

            if (!await roleManager.RoleExistsAsync(RoleType.Tenant))
            {
                await roleManager.CreateAsync(new ApplicationRole {Name =  RoleType.Tenant });
            }
        }

        private static async Task SeedClaimsForAdminAsync(RoleManager<ApplicationRole> roleManager)
        {
            var adminRole = await roleManager.FindByNameAsync(RoleType.SystemAdmin.ToString());
            await AddAdminPermissionsClaimsAsync(roleManager, adminRole);
        }
        private static async Task SeedClaimsForTenantAsync(RoleManager<ApplicationRole> roleManager)
        {
            var tenantRole = await roleManager.FindByNameAsync(RoleType.Tenant.ToString());
            await AddTenantPermissionsClaimsAsync(roleManager, tenantRole);
        }

        private static async Task AddAdminPermissionsClaimsAsync(RoleManager<ApplicationRole> roleManager, ApplicationRole role)
        {
            var allClaims = await roleManager.GetClaimsAsync(role);
            var allPermissions = SystemPermissions.GenerateAllPermissions();

            foreach (var permission in allPermissions)
            {
                if (!allClaims.Any(c => c.Type == PermissionKeyWord.Permission && c.Value == permission))
                    await roleManager.AddClaimAsync(role, new Claim(PermissionKeyWord.Permission, permission));
            }
        }

        private static async Task AddTenantPermissionsClaimsAsync(RoleManager<ApplicationRole> roleManager, ApplicationRole role)
        {
            var allClaims = await roleManager.GetClaimsAsync(role);
            var allPermissions = OrganizationPermissions.GenerateAllPermissions();

            foreach (var permission in allPermissions)
            {
                if (!allClaims.Any(c => c.Type == PermissionKeyWord.Permission && c.Value == permission))
                    await roleManager.AddClaimAsync(role, new Claim(PermissionKeyWord.Permission, permission));
            }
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
                    FirstName = "Admin",
                    LastName = "Eladmin",
                    PhoneNumber = "1234560",
                    PhoneCode = "+20",
                    CreatedBy = Guid.Empty,
                    CreatedDateUtc = DateTime.UtcNow,
                    LastLoginDate = DateTime.UtcNow,
                    UserState = UserStateType.Active
                };
                var result = await userManager.CreateAsync(adminUser, "123456");
                await userManager.AddToRoleAsync(adminUser, RoleType.SystemAdmin);
            }
        }

    }
}
