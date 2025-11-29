namespace ShopOrbit.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }          

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }

    public Guid CategoryId { get; set; }  
    public Category Category { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}