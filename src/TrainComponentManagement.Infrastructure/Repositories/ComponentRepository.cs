using Microsoft.EntityFrameworkCore;
using TrainComponentManagement.Domain.Entities;
using TrainComponentManagement.Infrastructure.Data;

namespace TrainComponentManagement.Infrastructure.Repositories;

public class ComponentRepository : IComponentRepository
{
    private readonly ApplicationDbContext _context;

    public ComponentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Component?> GetByIdAsync(int id)
    {
        return await _context.Components
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Component?> GetByIdForUpdateAsync(int id)
    {
        return await _context.Components
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<RepositoryPagedResult<Component>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        string? searchTerm = null)
    {
        var query = _context.Components.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToUpper();
            query = query.Where(c => 
                c.Name.ToUpper().Contains(term) || 
                c.UniqueNumber.ToUpper().Contains(term));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageNumber * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new RepositoryPagedResult<Component>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<Component> AddAsync(Component component)
    {
        await _context.Components.AddAsync(component);
        return component;
    }

    public Task UpdateAsync(Component component)
    {
        _context.Components.Update(component);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var component = await _context.Components.FindAsync(id);
        if (component != null)
        {
            _context.Components.Remove(component);
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Components
            .AnyAsync(x => x.Id == id);
    }

    public async Task<bool> UniqueNumberExistsAsync(string uniqueNumber, int? excludeId = null)
    {
        var query = _context.Components
            .Where(x => x.UniqueNumber == uniqueNumber.ToUpper().Trim());

        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}

