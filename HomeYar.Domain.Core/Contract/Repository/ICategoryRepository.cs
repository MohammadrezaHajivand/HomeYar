
using HomeYar.Domain.Core.Dto;

namespace HomeYar.Domain.Core.Contract.Repository;

public interface ICategoryRepository
{
    Task<CategoryDto> CreateAsync(CategoryDto dto);
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto?> UpdateAsync(CategoryDto dto);
}


