using Event_Management_API.Models;

namespace Event_Management_API.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();

        Task AddEventAsync(Event evt);
        Task DeleteEventAsync(Event evt);
        IQueryable<Event> GetAllEvents();
        Task<Event?> GetEventByIdAsync(int id);
        Task UpdateEventAsync(Event evt);
        Task<int> SaveChangesAsync();
    }
}