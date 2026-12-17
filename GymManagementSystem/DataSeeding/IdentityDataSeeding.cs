using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Abdelrahman",
                    LastName = "Hathout",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01095498159"
                };
                var admin = new ApplicationUser()
                {
                    FirstName = "Reham",
                    LastName = "Hamdy",
                    UserName = "DeskAdmin",
                    Email = "Desk@gym.com",
                    PhoneNumber = "01595498159"
                };
                var user = new ApplicationUser()
                {
                    FirstName = "Peace",
                    LastName = "Bird",
                    UserName = "PeaceBird",
                    Email = "generalmody200@gmail.com",
                    PhoneNumber = "01035179780"
                };

                var result = await userManager.CreateAsync(superAdmin, "Admin@5302");
                if(result.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                result = await userManager.CreateAsync(admin, "Desk@9502");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                result = await userManager.CreateAsync(user, "User@9502");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");

                logger.LogInformation("Identity Users Seeded");
            }
        }
    }
}
