using TrainComponentManagement.Domain.Entities;

namespace TrainComponentManagement.Infrastructure.Repositories;

public interface IComponentRepository
{
    Task<Component?> GetByIdAsync(int id);
    Task<Component?> GetByIdForUpdateAsync(int id);
    Task<RepositoryPagedResult<Component>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null);
    Task<Component> AddAsync(Component component);
    Task UpdateAsync(Component component);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> UniqueNumberExistsAsync(string uniqueNumber, int? excludeId = null);
    Task<int> SaveChangesAsync();
}

public class RepositoryPagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 0;
    public bool HasNextPage => PageNumber < TotalPages - 1;
}

