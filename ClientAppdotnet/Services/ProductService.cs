using System.Net.Http.Json;

namespace ClientAppdotnet.Services;

public class ProductService
{
    private readonly HttpClient _http;
    private List<Product>? _cachedProducts;
    private DateTime _lastFetchTime;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(2);

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Product>?> GetProductsAsync(CancellationToken token)
    {
        if (_cachedProducts != null && DateTime.Now - _lastFetchTime < _cacheDuration)
            return _cachedProducts;

        _cachedProducts = await _http.GetFromJsonAsync<List<Product>>(
            "http://localhost:5074/api/productslist",
            token
        );

        _lastFetchTime = DateTime.Now;
        return _cachedProducts;
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Stock { get; set; }
    public Category? Category { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
