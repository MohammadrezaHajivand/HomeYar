using HomeYar.Domain.Core.Contract.Repository;
using HomeYar.Domain.Core.Dto;
using HomeYar.Domain.Core.Entities;
using HomeYar.Infrastructure.EFCore.Persistence;

namespace HomeYar.Infrastructure.EFCore.Repository;

public class CategoryRepository(AppDbContext _context) : ICategoryRepository
{
    public async Task<CategoryDto> CreateAsync(CategoryDto dto)
    {
        var category = new Category
        {
            Title = dto.Title,
            ImagePath = dto.ImagePath
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        dto.Id = category.Id;
        return dto;
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return null;

        return new CategoryDto
        {
            Id = category.Id,
            Title = category.Title,
            ImagePath = category.ImagePath
        };
    }

    public async Task<CategoryDto?> UpdateAsync(CategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(dto.Id);
        if (category == null) return null;

        category.Title = dto.Title;
        category.ImagePath = dto.ImagePath;

        await _context.SaveChangesAsync();

        return dto;
    }
}
