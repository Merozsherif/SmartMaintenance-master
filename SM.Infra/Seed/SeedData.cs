using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SM.Application.Constants;
using SM.Core.Entities;
using SM.Infra.Data;

namespace SM.Infra.Seed;

public static class SeedData
{
      public static async Task InitializeAsync(IServiceProvider service)
      {
            using var scope = service.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            //sure creating database
            await context.Database.MigrateAsync();

            await SeedRolesAsync(roleManager);

            await SeedAdminUserAsync(userManager);
      }

      static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleMng)
      {
            string[] roles = [AppRoles.Admin, AppRoles.Manager, AppRoles.Technician];
            foreach (var role in roles)
            {
                  var roleExist = await roleMng.RoleExistsAsync(role);
                  if (!roleExist)
                  {
                        var newRole = new IdentityRole<int>
                        {
                              Name = role,
                              NormalizedName = role.ToLower(),
                        };

                        await roleMng.CreateAsync(newRole);
                  }
            }
      }

      static async Task SeedAdminUserAsync(UserManager<User> userMng)
      {
            const string ADMIN_EMAIL = "admin@smartmaintenance.com";
            const string ADMIN_PASSWORD = "Admin@123";
            var adminUser = await userMng.FindByEmailAsync(ADMIN_EMAIL);
            if (adminUser == null)
            {
                  var admin = new User
                  {
                        FullName = "System Admin",
                        UserName = ADMIN_EMAIL,
                        Email = ADMIN_EMAIL,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                  };

                  var result = await userMng.CreateAsync(admin, ADMIN_PASSWORD);

                  if (result.Succeeded)
                  {
                        await userMng.AddToRoleAsync(admin, "Admin");
                  }
            }
      }
}
