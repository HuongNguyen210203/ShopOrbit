using Microsoft.EntityFrameworkCore;
using ShopOrbit.Application.Common;
using ShopOrbit.Application.Products;
using ShopOrbit.Domain.Entities;

namespace ShopOrbit.Infrastructure.Persistence;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(
        ProductQuery query,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var productsQuery = _db.Products
            .AsNoTracking()
            .AsQueryable();

        if (query.CategoryId.HasValue)
        {
            productsQuery = productsQuery
                .Where(p => p.CategoryId == query.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            productsQuery = productsQuery.Where(p =>
                p.Name.Contains(search) ||
                (p.Description != null && p.Description.Contains(search)));
        }

        var totalItems = await productsQuery.CountAsync(ct);

        var items = await productsQuery
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId
            })
            .ToListAsync(ct);

        return new PagedResult<ProductDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(ProductDto input, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var entity = new Product
        {
            Id = Guid.NewGuid(),
            Name = input.Name,
            Description = input.Description,
            Price = input.Price,
            StockQuantity = input.StockQuantity,
            ImageUrl = input.ImageUrl,
            IsActive = input.IsActive,
            CategoryId = input.CategoryId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Products.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, ProductDto input, CancellationToken ct = default)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity == null) return false;

        entity.Name = input.Name;
        entity.Description = input.Description;
        entity.Price = input.Price;
        entity.StockQuantity = input.StockQuantity;
        entity.ImageUrl = input.ImageUrl;
        entity.IsActive = input.IsActive;
        entity.CategoryId = input.CategoryId;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity == null) return false;

        _db.Products.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
