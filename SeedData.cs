using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ProjetoPIM4Web.Models;
using System;
using System.Threading.Tasks;
using System.Linq; // Adicionado para o método Any()

namespace ProjetoPIM4Web.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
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

            // Adicionar dados iniciais para Product
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            if (!context.Products.Any()) // Verifica a coleção Products
            {
                context.Products.AddRange( // Adiciona à coleção Products
                    new Product { Name = "Suporte Técnico", ProductId = "SUP001", Price = 0.00M, Category = "SuporteTecnico", Description = "Suporte Técnico Para Empresas", FabricationDate = DateTime.Now, InStock = true }, // Instância de Product
                    new Product { Name = "Sistema de Vendas", ProductId = "SIS001", Price = 999.99M, Category = "Infraestrutura", Description = "Sistema de Vendas Para Empresas", FabricationDate = DateTime.Now, InStock = true } // Instância de Product
                );
                await context.SaveChangesAsync();
            }

        }
    }
}
