// Services/IEventService.cs
using EventEase.Models;

namespace EventEase.Services;

public interface IEventService
{
    Task<List<Event>> GetEventsAsync();
    Task<Event?> GetEventByIdAsync(int id);
    Task RegisterAsync(RegistrationModel registration);
    Task<List<AttendanceData>> GetAttendanceAsync();
}

public class AttendanceData
{
    public string EventName { get; set; }
    public List<string> Attendees { get; set; } = new();
}