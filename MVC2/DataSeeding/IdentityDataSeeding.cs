using Microsoft.AspNetCore.Identity;
using MVC2.Entities.Identity;

namespace MVC2.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }

            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gym.com",
                    PhoneNumber = "01275938402"
                };

                var result = await userManager.CreateAsync(superAdmin, "P@ssW0rd");
                if(result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");


                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "Desk@gym.com",
                    PhoneNumber = "01275938402"
                };

                result = await userManager.CreateAsync(admin, "P@ssW0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");

                var user = new ApplicationUser()
                {
                    FirstName = "doha",
                    LastName = "Test",
                    UserName = "Test",
                    Email = "doha.soliman.gado@gmail.com",
                    PhoneNumber = "01275938402"
                };

                result = await userManager.CreateAsync(user, "P@ssW0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(user, "Admin");
            }
        }
    }
}
