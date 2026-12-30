using System.Text.Json;
using Employee.Contracts.Dtos;
using Employee.Models;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Shared.Contacts.Pagination;

namespace Employee.Repository.Employee;


public class CacheEmployeeRepositor(IEmployeeRepository repository, IDistributedCache cache, ILogger<CacheEmployeeRepositor> logger) : IEmployeeRepository
{
    private const string VersionKey = "employees:version";

    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public void CreateEmployee(EmployeeEntity employee) => repository.CreateEmployee(employee);

    public void CreateDesignation(Designation designation) => repository.CreateDesignation(designation);
    public void UpdateEmployee(EmployeeEntity employee) => repository.UpdateEmployee(employee);

    public async Task<EmployeeEntity> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetEmployeeByIdAsync(id, cancellationToken);

    public Task<ICollection<EmployeeDto>> GetEmployeeAsync(PaginationRequest pagination, CancellationToken cancellationToken)
        => GetOrAddAsync(
            $"list:{pagination.LastPageKey}:{pagination.Page}:{pagination.PageSize}",
            () => repository.GetEmployeeAsync(pagination, cancellationToken),
            cancellationToken);

    public Task<int> CountEmployeesAsync(CancellationToken cancellationToken)
        => GetOrAddAsync("count", () => repository.CountEmployeesAsync(cancellationToken), cancellationToken);

    public Task<ICollection<Designation>> GetDesignationsAsync(CancellationToken cancellationToken)
        => repository.GetDesignationsAsync(cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await repository.SaveChangesAsync(cancellationToken);

        try
        {
            await cache.SetStringAsync(VersionKey, Guid.NewGuid().ToString("N"), CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not clear the employee cache");
        }
    }

    private async Task<T> GetOrAddAsync<T>(string name, Func<Task<T>> loadFromDatabase, CancellationToken cancellationToken)
    {
        string? key = null;
        try
        {
            var version = await cache.GetStringAsync(VersionKey, cancellationToken) ?? "0";
            key = $"employees:{version}:{name}";

            var json = await cache.GetStringAsync(key, cancellationToken);
            if (json is not null && JsonSerializer.Deserialize<T>(json) is { } cached)
            {
                logger.LogDebug("Cache hit for {CacheKey}", key);
                return cached;
            }

            logger.LogDebug("Cache miss for {CacheKey}", key);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not read {CacheName} from the employee cache", name);
            key = null;
        }

        var value = await loadFromDatabase();
        if (key is null) return value;

        try
        {
            await cache.SetStringAsync(key, JsonSerializer.Serialize(value), CacheOptions, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not write {CacheKey} to the employee cache", key);
        }

        return value;
    }
}
