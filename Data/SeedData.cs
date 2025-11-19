using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web_shoe.Models;

namespace Web_shoe.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // apply pending migrations
            await context.Database.MigrateAsync();

            // seed roles and admin
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            const string adminRole = "Admin";
            const string adminEmail = "admin@webshoe.local";
            const string adminPassword = "P@ssword123!";

            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Site Admin"
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRole);
                }
            }

            if (context.Categories.Any())
            {
                return;   // DB has been seeded
            }

            var cat1 = new Category { Name = "Men", Slug = "men", Description = "Men shoes" };
            var cat2 = new Category { Name = "Women", Slug = "women", Description = "Women shoes" };

            var brand1 = new Brand { Name = "FastShoe", Slug = "fastshoe" };
            var brand2 = new Brand { Name = "ComfortCo", Slug = "comfortco" };

            context.Categories.AddRange(cat1, cat2);
            context.Brands.AddRange(brand1, brand2);

            var p1 = new Product
            {
                Title = "Runner 3000",
                Slug = "runner-3000",
                Description = "Lightweight running shoe.",
                Price = 79.99m,
                Stock = 50,
                Category = cat1,
                Brand = brand1
            };

            var p2 = new Product
            {
                Title = "Classic Slip-on",
                Slug = "classic-slip-on",
                Description = "Everyday comfortable slip-on.",
                Price = 49.50m,
                Stock = 30,
                Category = cat2,
                Brand = brand2
            };

            context.Products.AddRange(p1, p2);

            context.ProductImages.AddRange(
                new ProductImage { Product = p1, Url = "/images/runner-3000-main.jpg", IsMain = true },
                new ProductImage { Product = p2, Url = "/images/classic-slip-on-main.jpg", IsMain = true }
            );

            // add variants
            context.ProductVariants.AddRange(
                new ProductVariant { Product = p1, SKU = "RUN3000-BLK-42", Size = "42", Color = "Black", Price = 79.99m, Stock = 10 },
                new ProductVariant { Product = p1, SKU = "RUN3000-BLK-43", Size = "43", Color = "Black", Price = 79.99m, Stock = 8 },
                new ProductVariant { Product = p2, SKU = "CLSLIP-WHT-38", Size = "38", Color = "White", Price = 49.50m, Stock = 15 }
            );

            await context.SaveChangesAsync();
        }
    }
}
