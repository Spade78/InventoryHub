using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins("http://localhost:5170")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddMemoryCache();

var app = builder.Build();
app.UseCors("AllowClient");

app.MapGet("/api/productslist", (IMemoryCache cache) =>
{
    const string cacheKey = "products_cache";

    if (!cache.TryGetValue(cacheKey, out List<Product>? products))
    {
        products = new List<Product>
        {
            new(1, "Laptop", 1200.50, 25, new Category(101, "Electronics")),
            new(2, "Headphones", 50.00, 100, new Category(102, "Accessories"))
        };

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        cache.Set(cacheKey, products, cacheOptions);
        Console.WriteLine("✅ Products loaded and cached at " + DateTime.Now);
    }
    else
    {
        Console.WriteLine("♻️ Serving products from cache");
    }

    return Results.Ok(products);
});

app.Run();
