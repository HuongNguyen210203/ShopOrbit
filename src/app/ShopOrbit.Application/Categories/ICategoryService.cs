using ShopOrbit.Application.Categories;

namespace ShopOrbit.Application.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CategoryDto input, CancellationToken ct = default);
    Task<bool> UpdateAsync(Guid id, CategoryDto input, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
