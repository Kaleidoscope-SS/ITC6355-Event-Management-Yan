using EventManagement.Models;

namespace EventManagement.Repositories;

/// <summary>
/// Data-access contract for events. Controllers depend on this, not on EF Core.
/// </summary>
public interface IEventRepository
{
    Task<IReadOnlyList<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(int id);
    Task AddAsync(Event newEvent);
    Task UpdateAsync(Event existingEvent);
    Task DeleteAsync(Event existingEvent);
    Task<bool> ExistsAsync(int id);
}
