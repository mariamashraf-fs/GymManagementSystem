using GymManagementSystem.Entities.Identites;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(UserManager<ApplicationUser> userManage, RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!userManage.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FName = "Mariam",
                    LName = "Ashraf",
                    Email = "mariamashraffffff999@gmail.com",
                    UserName = "Mariam_Ashraf",
                    PhoneNumber = "01026937607"
                };
                var Admin2 = new ApplicationUser()
                {
                    FName = "Youssef",
                    LName = "Khaled",
                    Email = "youssef.khaled@gmail.com",
                    UserName = "Youssef_Khaled",
                    PhoneNumber = "01099887755"
                };
                var Admin1 = new ApplicationUser()
                {
                    FName = "Omar",
                    LName = "Mostafa",
                    Email = "omar.mostafa@gmail.com",
                    UserName = "Omar_Mostafa",
                    PhoneNumber = "01122334455"
                };

                // IdentityResult [bool success,Errors]
                var super = await userManage.CreateAsync(superAdmin, "P@ssw0rd");
                if (super.Succeeded)
                    await userManage.AddToRoleAsync(superAdmin, "SuperAdmin");

                var admin1 = await userManage.CreateAsync(Admin1, "P@ssw0rd");
                if (admin1.Succeeded)
                    await userManage.AddToRoleAsync(Admin1, "Admin");

                var admin2 = await userManage.CreateAsync(Admin2, "P@ssw0rd");
                if (admin2.Succeeded)
                    await userManage.AddToRoleAsync(Admin2, "Admin");


                logger.LogInformation("Users and rolles seeded successfully");
            }


        }
    }
}