using Microsoft.AspNetCore.Identity;

namespace ApiPracticWork.Database;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> passwordHasher)
    {
        if (!await db.Users.AnyAsync(u => u.Username == "admin"))
        {
            var admin = new User { Username = "admin", Role = "Admin", IsActive = true };
            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin123!");
            db.Users.Add(admin);
        }

        if (!await db.Users.AnyAsync(u => u.Username == "customer1"))
        {
            var c1 = new User { Username = "customer1", Role = "Customer", IsActive = true };
            c1.PasswordHash = passwordHasher.HashPassword(c1, "User123!");
            db.Users.Add(c1);
        }

        if (!await db.Users.AnyAsync(u => u.Username == "customer2"))
        {
            var c2 = new User { Username = "customer2", Role = "Customer", IsActive = true };
            c2.PasswordHash = passwordHasher.HashPassword(c2, "User123!");
            db.Users.Add(c2);
        }

        await db.SaveChangesAsync();

        if (!await db.Categories.AnyAsync())
        {
            var category = new Category { Name = "Электроника" };
            db.Categories.Add(category);
            await db.SaveChangesAsync();

            db.Products.Add(new Product
            {
                Name = "Ноутбук",
                Price = 75000,
                StockQuantity = 10,
                CategoryId = category.Id
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Orders.AnyAsync())
        {
            var c1 = await db.Users.FirstAsync(u => u.Username == "customer1");
            var c2 = await db.Users.FirstAsync(u => u.Username == "customer2");

            db.Orders.AddRange(
                new Order { UserId = c1.Id },
                new Order { UserId = c2.Id }
            );
            await db.SaveChangesAsync();
        }
    }
}