using GYMSystem.Enities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GYMSystem.DataSeeding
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
                var SuperAdmin = new ApplicationUser()
                {
                    FirstName = "Yousef",
                    LastName = "Mohamed",
                    UserName = "YousefMohamed",
                    Email = "YousefMohame8i8@gmail.com",
                    PhoneNumber = "01011948792"
                };

                var IsValid = await userManager.CreateAsync(SuperAdmin, "P@sswOrd123");

                if (IsValid.Succeeded)
                    await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");

                var Admin = new ApplicationUser()
                {
                    FirstName = "User1",
                    LastName = ".",
                    UserName = "User1.",
                    Email = "gymuser@gmail.com",
                    PhoneNumber = "0123456789"
                };

                IsValid = await userManager.CreateAsync(Admin, "P@sswOrd1234");

                if (IsValid.Succeeded)
                    await userManager.AddToRoleAsync(Admin, "Admin");

                var user = new ApplicationUser()
                {
                    FirstName = "Yousef",
                    LastName = "Mohamed",
                    UserName = "Yousef",
                    Email = "YousefMohame8i8@gmail.com",
                    PhoneNumber = "01011948792"
                };

                IsValid = await userManager.CreateAsync(Admin, "P@sswOrd");

                if (IsValid.Succeeded)
                    await userManager.AddToRoleAsync(Admin, "SuperAdmin");

            }
        }

    }
}
