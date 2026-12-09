using CharlottePipe.Demo.Contracts;
using CharlottePipe.Demo.Server.Data;
using CharlottePipe.Demo.Server.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersDatabase")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("Client", policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(db);
}

app.UseHttpsRedirection();
app.UseCors("Client");
app.MapOpenApi();
app.MapScalarApiReference("/swagger");

app.MapGet("/api/products", async (AppDbContext db) =>
{
    return await db.Products
        .AsNoTracking()
        .Where(product => product.IsActive)
        .OrderBy(product => product.Name)
        .Select(product => new ProductDto(
            product.Id,
            product.Name,
            product.Category,
            product.UnitPrice))
        .ToListAsync();
});

app.MapGet("/api/locations", async (AppDbContext db) =>
{
    return await db.Locations
        .AsNoTracking()
        .OrderBy(location => location.Name)
        .Select(location => new LocationDto(
            location.Id,
            location.Name,
            location.City,
            location.State))
        .ToListAsync();
});

app.MapGet("/api/orders", async (AppDbContext db) =>
{
    return await db.Orders
        .AsNoTracking()
        .Include(order => order.Location)
        .Include(order => order.Items)
            .ThenInclude(item => item.Product)
        .OrderByDescending(order => order.OrderedAtUtc)
        .Select(order => new OrderDto(
            order.Id,
            order.OrderNumber,
            order.OrderedAtUtc,
            order.Status,
            order.Location.Name,
            order.Items.Sum(item => item.Quantity * item.UnitPrice),
            order.Items.Select(item => new OrderItemDto(
                item.ProductId,
                item.Product.Name,
                item.Quantity,
                item.UnitPrice)).ToList()))
        .ToListAsync();
});

app.MapGet("/api/orders/cost-by-product-type", async (int? days, AppDbContext db) =>
{
    var numberOfDays = Math.Clamp(days ?? 30, 1, 365);
    var startDate = DateTime.UtcNow.Date.AddDays(-numberOfDays + 1);

    var items = await db.OrderItems
        .AsNoTracking()
        .Where(item => item.Order.OrderedAtUtc >= startDate)
        .Select(item => new
        {
            item.Order.OrderedAtUtc,
            ProductCategory = item.Product.Category,
            Cost = item.Quantity * item.UnitPrice
        })
        .ToListAsync();

    return items
        .GroupBy(item => new
        {
            Date = DateOnly.FromDateTime(item.OrderedAtUtc),
            item.ProductCategory
        })
        .OrderBy(group => group.Key.Date)
        .ThenBy(group => group.Key.ProductCategory)
        .Select(group => new DailyProductCostDto(
            group.Key.Date,
            group.Key.ProductCategory,
            group.Sum(item => item.Cost)))
        .ToList();
});

app.MapPost("/api/orders", async (CreateOrderRequestDto request, AppDbContext db) =>
{
    if (request.LocationId <= 0 || request.Items is null || request.Items.Count == 0)
    {
        return Results.BadRequest("An order must include a location and at least one product.");
    }

    if (request.Items.Any(item => item.Quantity <= 0))
    {
        return Results.BadRequest("Order quantities must be greater than zero.");
    }

    var locationExists = await db.Locations.AnyAsync(location => location.Id == request.LocationId);
    if (!locationExists)
    {
        return Results.BadRequest("The selected location does not exist.");
    }

    var productIds = request.Items.Select(item => item.ProductId).Distinct().ToArray();
    var products = await db.Products
        .Where(product => productIds.Contains(product.Id) && product.IsActive)
        .ToDictionaryAsync(product => product.Id);

    if (products.Count != productIds.Length)
    {
        return Results.BadRequest("One or more selected products do not exist or are inactive.");
    }

    var order = new Order
    {
        OrderNumber = $"CP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
        OrderedAtUtc = DateTime.UtcNow,
        LocationId = request.LocationId,
        Items = request.Items.Select(item => new OrderItem
        {
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            UnitPrice = products[item.ProductId].UnitPrice
        }).ToList()
    };

    db.Orders.Add(order);
    await db.SaveChangesAsync();

    return Results.Created($"/api/orders/{order.Id}", new { order.Id, order.OrderNumber });
});

app.Run();
