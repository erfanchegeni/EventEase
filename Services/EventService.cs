// Services/EventService.cs
using EventEase.Models;

namespace EventEase.Services;

public class EventService : IEventService
{
    private List<Event> _events = new();
    private List<RegistrationModel> _registrations = new();

    public EventService()
    {
    //Sample Data
        _events = new List<Event>
        {
            new Event { Id = 1, Name = "Tech Conference 2026", Date = DateTime.Now.AddDays(30), Location = "Toronto", Description = "Annual tech conference" },
            new Event { Id = 2, Name = "Music Festival", Date = DateTime.Now.AddDays(45), Location = "Dortmund", Description = "Summer music festival" },
            new Event { Id = 3, Name = "Art Exhibition", Date = DateTime.Now.AddDays(60), Location = "Paris", Description = "Modern art exhibition" }
        };
    }

    public Task<List<Event>> GetEventsAsync() => Task.FromResult(_events);

    public Task<Event?> GetEventByIdAsync(int id) =>
        Task.FromResult(_events.FirstOrDefault(e => e.Id == id));

    public Task RegisterAsync(RegistrationModel registration)
    {
        _registrations.Add(registration);
        return Task.CompletedTask;
    }

    public Task<List<AttendanceData>> GetAttendanceAsync()
    {
        var data = _events.Select(e => new AttendanceData
        {
            EventName = e.Name,
            Attendees = _registrations
                .Where(r => r.SelectedEventId == e.Id)
                .Select(r => r.FullName)
                .ToList()
        }).ToList();

        return Task.FromResult(data);
    }
}