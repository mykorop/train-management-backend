using AutoMapper;
using Microsoft.Extensions.Logging;
using TrainComponentManagement.Application.DTOs;
using TrainComponentManagement.Domain.Entities;
using TrainComponentManagement.Domain.Exceptions;
using TrainComponentManagement.Infrastructure.Repositories;

namespace TrainComponentManagement.Application.Services;

public class ComponentService : IComponentService
{
    private readonly IComponentRepository _repository;
    private readonly ILogger<ComponentService> _logger;
    private readonly IMapper _mapper;

    public ComponentService(
        IComponentRepository repository,
        ILogger<ComponentService> logger,
        IMapper mapper)
    {
        _repository = repository;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<PagedResult<ComponentDto>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        string? searchTerm = null)
    {
        if (pageNumber < 0) pageNumber = 0;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var result = await _repository.GetPagedAsync(pageNumber, pageSize, searchTerm);

        return new Application.DTOs.PagedResult<ComponentDto>
        {
            Items = _mapper.Map<IEnumerable<ComponentDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<ComponentDto> CreateAsync(CreateComponentDto dto)
    {
        if (await _repository.UniqueNumberExistsAsync(dto.UniqueNumber))
        {
            throw new ValidationException(
                $"Component with unique number '{dto.UniqueNumber}' already exists");
        }

        var component = new Component(
            dto.Name,
            dto.UniqueNumber,
            dto.CanAssignQuantity);

        var created = await _repository.AddAsync(component);
        await _repository.SaveChangesAsync();

        _logger.LogInformation(
            "Component created: ID={ComponentId}, Name={Name}, UniqueNumber={UniqueNumber}",
            created.Id, created.Name, created.UniqueNumber);

        return _mapper.Map<ComponentDto>(created);
    }

    public async Task<ComponentDto> UpdateAsync(int id, UpdateComponentDto dto)
    {
        var component = await _repository.GetByIdForUpdateAsync(id);

        if (component == null)
            throw new NotFoundException("Component", id);

        if (await _repository.UniqueNumberExistsAsync(dto.UniqueNumber, id))
        {
            throw new ValidationException(
                $"Component with unique number '{dto.UniqueNumber}' already exists");
        }

        component.UpdateName(dto.Name);
        component.UpdateUniqueNumber(dto.UniqueNumber);
        component.UpdateCanAssignQuantity(dto.CanAssignQuantity);

        await _repository.UpdateAsync(component);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Component updated: ID={ComponentId}", id);

        var updated = await _repository.GetByIdAsync(id);
        return _mapper.Map<ComponentDto>(updated!);
    }

    public async Task AssignQuantityAsync(int id, int quantity)
    {
        var component = await _repository.GetByIdForUpdateAsync(id);

        if (component == null)
            throw new NotFoundException("Component", id);

        if (!component.CanAssignQuantity)
        {
            throw new ValidationException(
                $"Component '{component.Name}' does not support quantity assignment");
        }

        if (quantity <= 0)
        {
            throw new ValidationException("Quantity must be a positive integer");
        }

        component.AssignQuantity(quantity);
        await _repository.UpdateAsync(component);
        await _repository.SaveChangesAsync();

        _logger.LogInformation(
            "Quantity {Quantity} assigned to component ID={ComponentId}",
            quantity, id);
    }

    public async Task DeleteAsync(int id)
    {
        var exists = await _repository.ExistsAsync(id);

        if (!exists)
            throw new NotFoundException("Component", id);

        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Component deleted: ID={ComponentId}", id);
    }
}

