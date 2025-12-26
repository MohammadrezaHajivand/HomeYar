using HomeYar.Domain.Core.Contract.Repository;
using HomeYar.Domain.Core.Dto;
using HomeYar.Domain.Core.Entities;
using HomeYar.Infrastructure.EFCore.Persistence;

namespace HomeYar.Infrastructure.EFCore.Repository;

public class HomeServiceRepository(AppDbContext _context) : IHomeServiceRepository
{

    public async Task<HomeServiceDto> CreateAsync(HomeServiceDto dto)
    {
        var service = new HomeServices
        {
            Title = dto.Title,
            Description = dto.Description,
            BasePrice = dto.BasePrice,
            IsActive = dto.IsActive,
            CategoryId = dto.CategoryId
        };

        _context.HomeServices.Add(service);
        await _context.SaveChangesAsync();

        dto.Id = service.Id;
        return dto;
    }

    public async Task<HomeServiceDto?> GetByIdAsync(int id)
    {
        var service = await _context.HomeServices.FindAsync(id);
        if (service == null) return null;

        return new HomeServiceDto
        {
            Id = service.Id,
            Title = service.Title,
            Description = service.Description,
            BasePrice = service.BasePrice,
            IsActive = service.IsActive,
            CategoryId = service.CategoryId
        };
    }

    public async Task<HomeServiceDto?> UpdateAsync(HomeServiceDto dto)
    {
        var service = await _context.HomeServices.FindAsync(dto.Id);
        if (service == null) return null;

        service.Title = dto.Title;
        service.Description = dto.Description;
        service.BasePrice = dto.BasePrice;
        service.IsActive = dto.IsActive;
        service.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();

        return dto;
    }
}
