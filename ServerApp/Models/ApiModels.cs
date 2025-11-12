namespace ServerApp.Models;

public record Category(int Id, string Name);
public record Product(int Id, string Name, double Price, int Stock, Category Category);