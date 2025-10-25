using Microsoft.AspNetCore.Identity;
using ProjetoPIM4Web.Models;
using System.Threading.Tasks;

namespace ProjetoPIM4Web.Data
{
    public static class SeedData
    {
        public static async Task Initialize(UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
        {
            string adminRole = "Administrator";
            string adminUser = "admin@example.com";

            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            if (await userManager.FindByEmailAsync(adminUser) == null)
            {
                Users user = new Users
                {
                    UserName = adminUser,
                    Email = adminUser,
                    FirstName = "Admin",
                    LastName = "User",
                    EnterpriseId = "0000",
                    PhoneNumber = "11987654321" // Adicionando o telefone obrigatório
                };

                IdentityResult result = await userManager.CreateAsync(user, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, adminRole);
                }
            }
        }
    }
}
