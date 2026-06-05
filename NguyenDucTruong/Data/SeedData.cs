using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NguyenDucTruong.Models;

namespace NguyenDucTruong.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            await CreateRoleAsync(roleManager, "Admin");
            await CreateRoleAsync(roleManager, "Member");

            await CreateUserAsync(userManager, "admin", "admin@example.com", "Admin User", "Admin Address", "Admin@123", "Admin");
            await CreateUserAsync(userManager, "member", "member@example.com", "Member User", "Member Address", "Member@123", "Member");

            if (!await context.Categories.AnyAsync())
            {
                var phones = new Category { Name = "Dien thoai" };
                var laptops = new Category { Name = "Laptop" };
                var accessories = new Category { Name = "Phu kien" };

                context.Categories.AddRange(phones, laptops, accessories);
                await context.SaveChangesAsync();

                context.Products.AddRange(
                    new Product
                    {
                        Name = "iPhone 15",
                        Price = 19990000,
                        Description = "Dien thoai Apple, thiet ke gon dep.",
                        ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?auto=format&fit=crop&w=900&q=80",
                        CategoryId = phones.Id
                    },
                    new Product
                    {
                        Name = "Samsung Galaxy S24",
                        Price = 17990000,
                        Description = "Dien thoai Android man hinh dep.",
                        ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?auto=format&fit=crop&w=900&q=80",
                        CategoryId = phones.Id
                    },
                    new Product
                    {
                        Name = "Laptop Dell Inspiron",
                        Price = 15990000,
                        Description = "Laptop hoc tap va lam viec co ban.",
                        ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=80",
                        CategoryId = laptops.Id
                    },
                    new Product
                    {
                        Name = "Tai nghe Bluetooth",
                        Price = 590000,
                        Description = "Phu kien nghe nhac khong day.",
                        ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=80",
                        CategoryId = accessories.Id
                    });

                await context.SaveChangesAsync();
            }

            await UpdateSampleProductImagesAsync(context);
        }

        private static async Task CreateRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string userName,
            string email,
            string fullName,
            string address,
            string password,
            string roleName)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    FullName = fullName,
                    Address = address,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(user, password);
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                await userManager.AddToRoleAsync(user, roleName);
            }
        }

        private static async Task UpdateSampleProductImagesAsync(ApplicationDbContext context)
        {
            var imageUrls = new Dictionary<string, string>
            {
                ["iPhone 15"] = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?auto=format&fit=crop&w=900&q=80",
                ["Samsung Galaxy S24"] = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?auto=format&fit=crop&w=900&q=80",
                ["Laptop Dell Inspiron"] = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=900&q=80",
                ["Tai nghe Bluetooth"] = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=80"
            };

            var products = await context.Products.ToListAsync();

            foreach (var product in products)
            {
                if (string.IsNullOrWhiteSpace(product.ImageUrl)
                    && imageUrls.TryGetValue(product.Name, out var imageUrl))
                {
                    product.ImageUrl = imageUrl;
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
