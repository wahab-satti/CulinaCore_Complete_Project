using CulinaCore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CulinaCore.Data;

public static class SeedData
{
    private static readonly string[] IngredientNames =
    (
        "Chicken, Mutton, Beef, Chicken mince, Basmati rice, Sella rice, " +
        "Flour, Gram flour, Chickpeas, Red lentils, Black lentils, " +
        "Kidney beans, Potatoes, Tomatoes, Onions, Red onions, Garlic, " +
        "Ginger, Green chilies, Bell peppers, Spinach, Coriander, Mint, " +
        "Lemon, Limes, Yogurt, Cream, Milk, Butter, Ghee, Cheddar cheese, " +
        "Mozzarella, Cooking oil, Olive oil, Salt, Black pepper, " +
        "Red chili powder, Kashmiri chili, Turmeric, Cumin seeds, " +
        "Ground cumin, Coriander seeds, Garam masala, Biryani masala, " +
        "Karahi masala, Tikka masala, Cinnamon, Green cardamom, " +
        "Black cardamom, Cloves, Bay leaves, Star anise, Fenugreek leaves, " +
        "Tamarind, Vinegar, Tomato paste, Tomato puree, Ketchup, " +
        "Mayonnaise, Burger buns, Naan dough, Pita bread, Vermicelli, " +
        "Rice flour, Sugar, Brown sugar, Cornflour, Eggs, Almonds, " +
        "Pistachios, Raisins, Desiccated coconut, Khoya, Rose water, " +
        "Saffron, Tea leaves, Mango pulp, Bananas, Ice cream, Soda water, " +
        "Wheat, Carrots, Lettuce"
    ).Split(", ");

    private static readonly (
        string Name,
        string Category,
        decimal Cost,
        string Ingredients
    )[] Products =
    [
        ("Chicken Karahi", "Dish", 1450,
            "Chicken, Tomatoes, Ginger, Garlic, Green chilies, Cooking oil, Salt, Red chili powder"),
        ("Mutton Karahi", "Dish", 2450,
            "Mutton, Tomatoes, Ginger, Garlic, Green chilies, Cooking oil, Salt, Red chili powder"),
        ("Chicken Biryani", "Dish", 850,
            "Chicken, Basmati rice, Onions, Yogurt, Ghee, Biryani masala, Mint, Coriander"),
        ("Beef Biryani", "Dish", 980,
            "Beef, Basmati rice, Onions, Yogurt, Ghee, Biryani masala, Mint, Coriander"),
        ("Chicken Pulao", "Dish", 780,
            "Chicken, Basmati rice, Onions, Yogurt, Cinnamon, Green cardamom, Black cardamom"),
        ("Nihari", "Dish", 1250,
            "Beef, Flour, Ginger, Garlic, Red chili powder, Ground cumin, Coriander, Cooking oil"),
        ("Haleem", "Dish", 900,
            "Beef, Wheat, Red lentils, Black lentils, Chickpeas, Ginger, Garam masala"),
        ("Chicken Handi", "Dish", 1120,
            "Chicken, Tomatoes, Cream, Yogurt, Ginger, Garlic, Karahi masala"),
        ("Mutton Korma", "Dish", 1850,
            "Mutton, Yogurt, Onions, Ghee, Green cardamom, Cinnamon, Garam masala"),
        ("Seekh Kebab", "Dish", 720,
            "Beef, Onions, Green chilies, Ground cumin, Garam masala, Coriander"),
        ("Chapli Kebab", "Dish", 760,
            "Beef, Onions, Tomatoes, Eggs, Gram flour, Coriander seeds, Red chili powder"),
        ("Chicken Tikka", "Dish", 890,
            "Chicken, Yogurt, Tikka masala, Lemon, Cooking oil, Ginger, Garlic"),
        ("Malai Boti", "Dish", 950,
            "Chicken, Cream, Yogurt, Cheddar cheese, Black pepper, Lemon"),
        ("Daal Makhani", "Dish", 650,
            "Black lentils, Red lentils, Cream, Butter, Tomatoes, Ginger, Garlic"),
        ("Chana Masala", "Dish", 590,
            "Chickpeas, Tomatoes, Onions, Ginger, Garlic, Ground cumin, Coriander"),
        ("Aloo Palak", "Dish", 520,
            "Potatoes, Spinach, Tomatoes, Onions, Garlic, Turmeric, Cooking oil"),
        ("Beef Chapli Burger", "Dish", 790,
            "Beef, Burger buns, Onions, Tomatoes, Cheddar cheese, Mayonnaise, Ketchup"),
        ("Chicken Zinger Burger", "Dish", 850,
            "Chicken, Burger buns, Flour, Eggs, Mayonnaise, Lettuce, Cheddar cheese"),

        ("Sweet Lassi", "Drink", 280, "Yogurt, Milk, Sugar"),
        ("Salted Lassi", "Drink", 260, "Yogurt, Milk, Salt"),
        ("Mint Lemonade", "Drink", 320, "Lemon, Mint, Sugar, Soda water"),
        ("Mango Shake", "Drink", 390, "Mango pulp, Milk, Sugar, Ice cream"),
        ("Masala Chai", "Drink", 180,
            "Milk, Tea leaves, Sugar, Green cardamom, Cinnamon"),

        ("Gulab Jamun", "Dessert", 320,
            "Khoya, Flour, Sugar, Rose water, Green cardamom"),
        ("Kheer", "Dessert", 350,
            "Milk, Basmati rice, Sugar, Almonds, Pistachios, Green cardamom"),
        ("Shahi Tukray", "Dessert", 380,
            "Pita bread, Milk, Sugar, Cream, Almonds, Pistachios, Saffron"),
        ("Gajar Halwa", "Dessert", 390,
            "Carrots, Milk, Ghee, Sugar, Khoya, Almonds"),
        ("Ras Malai", "Dessert", 420,
            "Milk, Sugar, Pistachios, Almonds, Saffron, Rose water"),
        ("Zarda", "Dessert", 300,
            "Sella rice, Sugar, Ghee, Raisins, Almonds, Green cardamom"),
        ("Kulfi", "Dessert", 340,
            "Milk, Cream, Sugar, Pistachios, Almonds, Saffron")
    ];

    private const string DemoSalesSeedMarker = "Demo sales history v1";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();

        // If the database already has accounts, add the sales history if needed.
        if (await db.Users.AnyAsync())
        {
            await SeedDemoSalesIfMissingAsync(db);
            return;
        }

        var hasher =
            services.GetRequiredService<IPasswordHasher<AppUser>>();

        var users = new[]
        {
            new AppUser
            {
                Name = "System Administrator",
                Email = "admin@culinacore.local",
                Role = "Administrator"
            },
            new AppUser
            {
                Name = "Restaurant Manager",
                Email = "manager@culinacore.local",
                Role = "Restaurant Manager"
            },
            new AppUser
            {
                Name = "Inventory Manager",
                Email = "inventory@culinacore.local",
                Role = "Inventory Manager"
            },
            new AppUser
            {
                Name = "Kitchen Staff",
                Email = "kitchen@culinacore.local",
                Role = "Kitchen Staff"
            },
            new AppUser
            {
                Name = "Sales Clerk",
                Email = "sales@culinacore.local",
                Role = "Cashier / Sales Clerk"
            }
        };

        foreach (var user in users)
        {
            user.PasswordHash =
                hasher.HashPassword(user, "CulinaDemo!2026");
        }

        db.Users.AddRange(users);

        var ingredients = IngredientNames
            .Select((name, index) => new Ingredient
            {
                Sku = $"ING-{index + 1:000}",
                Name = name,
                Category = CategoryFor(name),
                Unit = UnitFor(name),
                ParLevel = 8 + index % 18,
                UnitCost = 90 + index * 7.35m,
                Supplier = index % 2 == 0
                    ? "Fresh Farms Supply"
                    : "City Wholesale"
            })
            .ToList();

        db.Ingredients.AddRange(ingredients);

        var menu = Products
            .Select((product, index) => new MenuItem
            {
                Sku = $"MENU-{index + 1:000}",
                Name = product.Name,
                Category = product.Category,
                Price = product.Cost,
                PrepMinutes = product.Category == "Drink"
                    ? 6
                    : product.Category == "Dessert"
                        ? 8
                        : 25,
                Description =
                    $"Freshly prepared {product.Name.ToLowerInvariant()} " +
                    "with carefully selected ingredients.",
                Yield = 1
            })
            .ToList();

        db.MenuItems.AddRange(menu);
        await db.SaveChangesAsync();

        foreach (var (product, menuItem) in Products.Zip(menu))
        {
            foreach (var ingredientName in product.Ingredients.Split(", "))
            {
                var ingredient = ingredients.First(
                    x => x.Name == ingredientName);

                var quantity = ingredient.Unit switch
                {
                    "each" => 1m,
                    "kg" => 0.12m,
                    _ => 0.08m
                };

                db.RecipeLines.Add(new RecipeLine
                {
                    MenuItemId = menuItem.Id,
                    IngredientId = ingredient.Id,
                    Quantity = quantity,
                    Unit = ingredient.Unit
                });
            }
        }

        var random = new Random(23);

        foreach (var ingredient in ingredients)
        {
            var quantity =
                ingredient.ParLevel * (random.Next(60, 180) / 100m);

            db.StockBatches.Add(new StockBatch
            {
                IngredientId = ingredient.Id,
                LotCode = $"LOT-{ingredient.Id:0000}",
                Quantity = quantity,
                ReceivedAt = DateTime.Today.AddDays(-random.Next(1, 15)),
                ExpiryDate = DateTime.Today.AddDays(random.Next(-1, 26))
            });
        }

        // Retain a few simple example tickets.
        foreach (var item in menu
                     .Where(x => x.Category == "Dish")
                     .Take(8))
        {
            var quantity = random.Next(2, 10);

            db.Sales.Add(new Sale
            {
                SoldAt = DateTime.Today
                    .AddDays(-random.Next(1, 21))
                    .AddHours(19),
                ServicePeriod = "Dinner",
                EnteredBy = users[1].Email,
                Total = item.Price * quantity,
                Lines =
                [
                    new SaleLine
                    {
                        MenuItemId = item.Id,
                        Quantity = quantity,
                        UnitPrice = item.Price
                    }
                ]
            });
        }

        await db.SaveChangesAsync();
        await SeedDemoSalesIfMissingAsync(db);
    }

    private static async Task SeedDemoSalesIfMissingAsync(AppDbContext db)
    {
        var alreadySeeded = await db.AuditEvents.AnyAsync(
            x => x.Action == DemoSalesSeedMarker);

        if (alreadySeeded)
            return;

        var menu = await db.MenuItems
            .Where(x => x.Available)
            .OrderBy(x => x.Id)
            .ToListAsync();

        if (menu.Count == 0)
            return;

        var today = DateTime.Today;
        var monday = today.AddDays(
            -(((int)today.DayOfWeek + 6) % 7));

        // Eight complete weeks, plus the current week through today.
        var firstDay = monday.AddDays(-56);
        var dayCount = (today - firstDay).Days + 1;
        var random = new Random(20260928);

        var weightedMenu = new List<MenuItem>();

        foreach (var item in menu)
        {
            var weight = item.Category switch
            {
                "Dish" => 3,
                "Drink" => 2,
                _ => 1
            };

            if (item.Name.Contains(
                    "Biryani",
                    StringComparison.OrdinalIgnoreCase) ||
                item.Name.Contains(
                    "Karahi",
                    StringComparison.OrdinalIgnoreCase) ||
                item.Name.Contains(
                    "Tikka",
                    StringComparison.OrdinalIgnoreCase) ||
                item.Name.Contains(
                    "Burger",
                    StringComparison.OrdinalIgnoreCase))
            {
                weight += 3;
            }

            for (var i = 0; i < weight; i++)
                weightedMenu.Add(item);
        }

        var demoSales = new List<Sale>();

        for (var dayOffset = 0; dayOffset < dayCount; dayOffset++)
        {
            var date = firstDay.AddDays(dayOffset);

            var isWeekend =
                date.DayOfWeek is DayOfWeek.Friday
                    or DayOfWeek.Saturday
                    or DayOfWeek.Sunday;

            foreach (var service in new[] { "Lunch", "Dinner" })
            {
                var saleTime = date.AddHours(
                    service == "Lunch" ? 13 : 20);

                if (saleTime > DateTime.Now)
                    saleTime = DateTime.Now.AddMinutes(-1);

                var sale = new Sale
                {
                    SoldAt = saleTime.AddMinutes(random.Next(0, 60)),
                    ServicePeriod = service,
                    EnteredBy = "demo-sales-seed@culinacore.local"
                };

                var requestedLineCount = Math.Min(
                    random.Next(2, 6),
                    menu.Count);

                var selectedMenuItemIds = new HashSet<int>();

                while (sale.Lines.Count < requestedLineCount)
                {
                    var item = weightedMenu[
                        random.Next(weightedMenu.Count)];

                    if (!selectedMenuItemIds.Add(item.Id))
                        continue;

                    var quantity = isWeekend
                        ? random.Next(2, 8)
                        : random.Next(1, 6);

                    sale.Lines.Add(new SaleLine
                    {
                        MenuItemId = item.Id,
                        Quantity = quantity,
                        UnitPrice = item.Price
                    });
                }

                sale.Total = sale.Lines.Sum(
                    line => line.Quantity * line.UnitPrice);

                demoSales.Add(sale);
            }
        }

        db.Sales.AddRange(demoSales);

        db.AuditEvents.Add(new AuditEvent
        {
            UserEmail = "system@culinacore.local",
            Action = DemoSalesSeedMarker,
            Details =
                $"Added {demoSales.Count} sample tickets for sales analysis."
        });

        await db.SaveChangesAsync();
    }

    private static string CategoryFor(string name) => name switch
    {
        "Chicken" or "Mutton" or "Beef" or "Chicken mince"
            => "Meat & poultry",

        "Basmati rice" or "Sella rice" or "Flour" or "Gram flour" or
        "Chickpeas" or "Red lentils" or "Black lentils" or
        "Kidney beans" or "Vermicelli" or "Rice flour" or "Wheat"
            => "Grains & pulses",

        "Milk" or "Yogurt" or "Cream" or "Butter" or "Ghee" or
        "Cheddar cheese" or "Mozzarella" or "Khoya" or "Ice cream"
            => "Dairy",

        "Tomatoes" or "Onions" or "Red onions" or "Garlic" or
        "Ginger" or "Green chilies" or "Bell peppers" or "Spinach" or
        "Coriander" or "Mint" or "Lemon" or "Limes" or "Potatoes" or
        "Carrots" or "Mango pulp" or "Bananas" or "Lettuce"
            => "Produce",

        _ => "Pantry & spices"
    };

    private static string UnitFor(string name) => name switch
    {
        "Milk" or "Yogurt" or "Cream" or "Cooking oil" or
        "Olive oil" or "Vinegar" or "Tomato puree" or
        "Soda water" or "Mango pulp"
            => "L",

        "Eggs" or "Burger buns" or "Naan dough" or
        "Pita bread" or "Bananas"
            => "each",

        _ => "kg"
    };
}