namespace ShopOrbit.Application.Products;

public class ProductQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public Guid? CategoryId { get; set; }  
    public string? Search { get; set; }    
}
