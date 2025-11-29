using ShopOrbit.Application.Common;

namespace ShopOrbit.Application.Products;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(ProductQuery query, CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(ProductDto input, CancellationToken ct = default);
    Task<bool> UpdateAsync(Guid id, ProductDto input, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}