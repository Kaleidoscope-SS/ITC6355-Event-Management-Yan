using System.Security.Claims;
using EventManagement.Models;
using EventManagement.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Controllers;

/// <summary>
/// CRUD for events. List is visible to all signed-in users;
/// Edit and Delete are restricted to the owner.
/// </summary>
[Authorize]
public class EventsController : Controller
{
    private readonly IEventRepository _events;

    public EventsController(IEventRepository events) => _events = events;

    // GET /Events
    public async Task<IActionResult> Index()
    {
        var all = await _events.GetAllAsync();
        return View(all);
    }

    // GET /Events/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var ev = await _events.GetByIdAsync(id);
        if (ev is null) return NotFound();
        return View(ev);
    }

    // GET /Events/Create
    [HttpGet]
    public IActionResult Create()
    {
        var model = new Event { Date = DateOnly.FromDateTime(DateTime.Today), Time = new TimeOnly(18, 0) };
        return View(model);
    }

    // POST /Events/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(nameof(Event.Title), nameof(Event.Description), nameof(Event.Date),
              nameof(Event.Time), nameof(Event.Location))] Event input)
    {
        if (!ModelState.IsValid) return View(input);

        input.OwnerId = CurrentUserId();
        input.CreatedAt = DateTime.UtcNow;
        await _events.AddAsync(input);

        TempData["StatusMessage"] = "Event created.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Events/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ev = await _events.GetByIdAsync(id);
        if (ev is null) return NotFound();
        if (!IsOwner(ev)) return Forbid();
        return View(ev);
    }

    // POST /Events/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind(nameof(Event.Title), nameof(Event.Description), nameof(Event.Date),
              nameof(Event.Time), nameof(Event.Location))] Event input)
    {
        var existing = await _events.GetByIdAsync(id);
        if (existing is null) return NotFound();
        if (!IsOwner(existing)) return Forbid();

        if (!ModelState.IsValid)
        {
            // Re-render with the user's edits but the original ownership context.
            input.Id = existing.Id;
            input.OwnerId = existing.OwnerId;
            input.Owner = existing.Owner;
            input.CreatedAt = existing.CreatedAt;
            return View(input);
        }

        existing.Title = input.Title;
        existing.Description = input.Description;
        existing.Date = input.Date;
        existing.Time = input.Time;
        existing.Location = input.Location;
        await _events.UpdateAsync(existing);

        TempData["StatusMessage"] = "Event updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Events/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _events.GetByIdAsync(id);
        if (ev is null) return NotFound();
        if (!IsOwner(ev)) return Forbid();
        return View(ev);
    }

    // POST /Events/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ev = await _events.GetByIdAsync(id);
        if (ev is null) return NotFound();
        if (!IsOwner(ev)) return Forbid();

        await _events.DeleteAsync(ev);
        TempData["StatusMessage"] = "Event deleted.";
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsOwner(Event ev) => ev.OwnerId == CurrentUserId();
}
