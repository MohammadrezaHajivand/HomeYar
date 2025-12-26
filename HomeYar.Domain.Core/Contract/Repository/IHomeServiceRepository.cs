using HomeYar.Domain.Core.Dto;

namespace HomeYar.Domain.Core.Contract.Repository;

public interface IHomeServiceRepository
{
    Task<HomeServiceDto> CreateAsync(HomeServiceDto dto);
    Task<HomeServiceDto?> GetByIdAsync(int id);
    Task<HomeServiceDto?> UpdateAsync(HomeServiceDto dto);
}
