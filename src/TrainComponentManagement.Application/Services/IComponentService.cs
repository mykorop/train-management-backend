using TrainComponentManagement.Application.DTOs;

namespace TrainComponentManagement.Application.Services;

public interface IComponentService
{
    Task<PagedResult<ComponentDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null);
    Task<ComponentDto> CreateAsync(CreateComponentDto dto);
    Task<ComponentDto> UpdateAsync(int id, UpdateComponentDto dto);
    Task AssignQuantityAsync(int id, int quantity);
    Task DeleteAsync(int id);
}


