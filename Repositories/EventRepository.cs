using EventManagement.Data;
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Repositories;

public class EventRepository : IEventRepository
{
    private readonly AppDbContext _db;

    public EventRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Event>> GetAllAsync()
    {
        return await _db.Events
            .Include(e => e.Owner)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Time)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Event?> GetByIdAsync(int id)
    {
        return _db.Events
            .Include(e => e.Owner)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AddAsync(Event newEvent)
    {
        _db.Events.Add(newEvent);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Event existingEvent)
    {
        _db.Events.Update(existingEvent);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Event existingEvent)
    {
        _db.Events.Remove(existingEvent);
        await _db.SaveChangesAsync();
    }

    public Task<bool> ExistsAsync(int id) =>
        _db.Events.AnyAsync(e => e.Id == id);
}
