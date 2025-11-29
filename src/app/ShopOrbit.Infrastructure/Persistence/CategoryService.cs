using Microsoft.EntityFrameworkCore;
using ShopOrbit.Application.Categories;
using ShopOrbit.Domain.Entities;

namespace ShopOrbit.Infrastructure.Persistence;


public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .ToListAsync(ct);
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(CategoryDto input, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var entity = new Category
        {
            Id = Guid.NewGuid(),
            Name = input.Name,
            Description = input.Description,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Categories.Add(entity);
        await _db.SaveChangesAsync(ct);

        return entity.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, CategoryDto input, CancellationToken ct = default)
    {
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity == null) return false;

        entity.Name = input.Name;
        entity.Description = input.Description;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity == null) return false;

        _db.Categories.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
