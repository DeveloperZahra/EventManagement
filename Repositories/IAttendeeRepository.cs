using Event_Management_API.Models;

namespace Event_Management_API.Repositories
{
    public interface IAttendeeRepository
    {
        Task<IEnumerable<Attendee>> GetAllAttendeesAsync();
        Task AddAttendeeAsync(Attendee attendee);
        Task DeleteAttendeeAsync(Attendee attendee);
        IQueryable<Attendee> GetAllAttendees();
        Task<Attendee> GetAttendeeByIdAsync(int id);
        IQueryable<Attendee> GetAttendeesByEventId(int eventId);
        Task UpdateAttendeeAsync(Attendee attendee);
    }
}