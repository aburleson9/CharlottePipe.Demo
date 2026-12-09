using CharlottePipe.Demo.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace CharlottePipe.Demo.Server.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product { Name = "PVC Pipe & Fittings", Category = "PVC", UnitPrice = 24.50m },
                new Product { Name = "Ductile Iron Pipe", Category = "Ductile Iron", UnitPrice = 86.75m },
                new Product { Name = "Copper Tube", Category = "Copper", UnitPrice = 42.25m });
        }

        if (!await db.Locations.AnyAsync())
        {
            db.Locations.AddRange(
                new Location { Name = "Charlotte Distribution Center", City = "Charlotte", State = "NC" },
                new Location { Name = "Atlanta Distribution Center", City = "Atlanta", State = "GA" },
                new Location { Name = "Nashville Distribution Center", City = "Nashville", State = "TN" });
        }

        await db.SaveChangesAsync();

        if (!await db.Orders.AnyAsync())
        {
            var products = await db.Products
                .ToDictionaryAsync(product => product.Name);
            var locations = await db.Locations
                .ToDictionaryAsync(location => location.Name);

            var pvc = products["PVC Pipe & Fittings"];
            var ductileIron = products["Ductile Iron Pipe"];
            var copper = products["Copper Tube"];

            db.Orders.AddRange(
                new Order
                {
                    OrderNumber = "CP-SEED-1001",
                    OrderedAtUtc = DateTime.UtcNow.AddDays(-12),
                    Status = "Completed",
                    LocationId = locations["Charlotte Distribution Center"].Id,
                    Items =
                    [
                        new OrderItem { ProductId = pvc.Id, Quantity = 120, UnitPrice = pvc.UnitPrice },
                        new OrderItem { ProductId = copper.Id, Quantity = 45, UnitPrice = copper.UnitPrice }
                    ]
                },
                new Order
                {
                    OrderNumber = "CP-SEED-1002",
                    OrderedAtUtc = DateTime.UtcNow.AddDays(-7),
                    Status = "Submitted",
                    LocationId = locations["Atlanta Distribution Center"].Id,
                    Items =
                    [
                        new OrderItem { ProductId = ductileIron.Id, Quantity = 32, UnitPrice = ductileIron.UnitPrice },
                        new OrderItem { ProductId = pvc.Id, Quantity = 80, UnitPrice = pvc.UnitPrice }
                    ]
                },
                new Order
                {
                    OrderNumber = "CP-SEED-1003",
                    OrderedAtUtc = DateTime.UtcNow.AddDays(-2),
                    Status = "Processing",
                    LocationId = locations["Nashville Distribution Center"].Id,
                    Items =
                    [
                        new OrderItem { ProductId = copper.Id, Quantity = 64, UnitPrice = copper.UnitPrice },
                        new OrderItem { ProductId = ductileIron.Id, Quantity = 18, UnitPrice = ductileIron.UnitPrice }
                    ]
                });

            await db.SaveChangesAsync();
        }

        if (!await db.Orders.AnyAsync(order => order.OrderNumber.StartsWith("CP-HIST-")))
        {
            var products = await db.Products.ToListAsync();
            var locations = await db.Locations.ToListAsync();
            var random = new Random(20260310);
            var historicalOrders = new List<Order>();

            for (var daysAgo = 180; daysAgo >= 1; daysAgo--)
            {
                var ordersToday = random.Next(2, 5);

                for (var orderIndex = 0; orderIndex < ordersToday; orderIndex++)
                {
                    var order = new Order
                    {
                        OrderNumber = $"CP-HIST-{daysAgo:000}-{orderIndex + 1:00}",
                        OrderedAtUtc = DateTime.UtcNow.Date
                            .AddDays(-daysAgo)
                            .AddHours(random.Next(7, 18))
                            .AddMinutes(random.Next(0, 60)),
                        Status = orderIndex == 0 ? "Completed" : "Processing",
                        LocationId = locations[random.Next(locations.Count)].Id
                    };

                    var selectedProductCount = random.Next(1, products.Count + 1);
                    foreach (var product in products.OrderBy(_ => random.Next()).Take(selectedProductCount))
                    {
                        order.Items.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            Quantity = random.Next(10, 151),
                            UnitPrice = product.UnitPrice
                        });
                    }

                    historicalOrders.Add(order);
                }
            }

            db.Orders.AddRange(historicalOrders);
            await db.SaveChangesAsync();
        }
    }
}
