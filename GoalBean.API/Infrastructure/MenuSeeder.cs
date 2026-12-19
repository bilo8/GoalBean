using GoalBean.DAL.Data;
using GoalBean.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.API.Infrastructure
{
    public static class MenuSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            var menu = new Dictionary<string, (string Name, decimal Price)[]>
            {
                ["Hot Drinks"] = new[]
                {
                    ("Espresso", 1.50m),
                    ("Double Espresso", 2.00m),
                    ("Turkish Coffee", 1.50m),
                    ("Americano", 2.00m),
                    ("Cappuccino", 2.50m),
                    ("Latte", 2.50m),
                    ("Spanish Latte", 3.00m),
                    ("Mocha", 3.00m),
                    ("White Mocha", 3.50m),
                    ("Hot Chocolate", 2.50m),
                    ("Nescafé with Milk", 1.50m),
                    ("Nescafé with Coffee Mate", 1.50m),
                    ("Tea", 1.00m)
                },

                ["Iced Drinks"] = new[]
                {
                    ("Iced Americano", 2.00m),
                    ("Iced Latte", 3.00m),
                    ("Iced Spanish Latte", 3.50m),
                    ("Iced Mocha", 3.50m),
                    ("Iced White Mocha", 4.00m),
                    ("Iced Caramel Latte", 3.50m),
                    ("Iced Tea", 2.00m),
                    ("Virgin Mojito", 3.00m)
                },

                ["Fresh Juice"] = new[]
                {
                    ("Orange Juice", 2.50m),
                    ("Carrot Juice", 2.50m),
                    ("Pomegranate Juice", 3.50m),
                    ("Lemonade", 2.00m)
                },

                ["Frappe"] = new[]
                {
                    ("Frappuccino", 4.00m),
                    ("Caramel Frappe", 4.00m),
                    ("Mocha Frappe", 4.00m)
                },

                ["Milkshakes"] = new[]
                {
                    ("Classic Shake", 3.50m),
                    ("Cookie Shake", 4.00m),
                    ("Lotus Shake", 4.50m),
                    ("Caramel Shake", 4.00m),
                    ("Strawberry Shake", 4.00m),
                    ("Chocolate Shake", 4.00m)
                },

                ["Beverages"] = new[]
                {
                    ("Water", 0.50m),
                    ("Soft Drink", 1.00m),
                    ("Sparkling Water", 1.50m),
                    ("Red Bull", 3.00m),
                    ("XXL", 2.00m)
                },

                ["Desserts"] = new[]
                {
                    ("Donut", 1.50m),
                    ("Éclair", 2.00m),
                    ("Cookie", 1.50m),
                    ("Brownie", 2.00m)
                },

                ["Snacks"] = new[]
                {
                    ("Butter Croissant", 1.50m),
                    ("Chocolate Croissant", 2.00m),
                    ("Chips", 1.00m)
                },

                ["House Specials"] = new[]
                {
                    ("Golden Goal", 3.50m),
                    ("Kickoff", 3.00m),
                    ("Hat-Trick", 3.50m)
                },

                ["Match Night Combos"] = new[]
                {
                    ("Kickoff Combo", 3.50m),
                    ("Half-Time Combo", 4.00m),
                    ("Match Duo", 5.50m),
                    ("Champions Combo", 8.00m)
                }
            };

            var categories = await context.Categories
                .Include(c => c.Products)
                .ToListAsync();

            foreach (var (categoryName, products) in menu)
            {
                var category = categories.FirstOrDefault(c =>
                    string.Equals(
                        c.Name,
                        categoryName,
                        StringComparison.OrdinalIgnoreCase));

                if (category == null)
                {
                    category = new Category
                    {
                        Name = categoryName
                    };

                    context.Categories.Add(category);
                }

                var existingNames = category.Products
                    .Select(p => p.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                foreach (var (name, price) in products)
                {
                    if (!existingNames.Add(name))
                        continue;

                    context.Products.Add(new Product
                    {
                        Name = name,
                        PriceUSD = price,
                        IsAvailable = true,
                        Category = category
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}