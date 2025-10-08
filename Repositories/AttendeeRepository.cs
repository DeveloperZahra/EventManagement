using Event_Management_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace Event_Management_API.Repositories
{
    public class AttendeeRepository : IAttendeeRepository
    {
        private readonly EventManagementDB _context;
        private readonly IMemoryCache _memoryCache;            // In-Memory Cache (local fast caching)
        private readonly IDistributedCache _distributedCache;  // Distributed Cache 


        private const string CacheKey = "Attendees";           // Cache key identifier



        public AttendeeRepository(EventManagementDB context, IMemoryCache memoryCache, IDistributedCache distributedCache)
        {
            _context = context;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }

        // =======
        // CREATE
        // =======

        // Asynchronous method to add a new attendee
        public async Task AddAttendeeAsync(Attendee attendee)
        {
            await _context.Attendees.AddAsync(attendee);  // Add asynchronously
            await _context.SaveChangesAsync();            // Save changes asynchronously
        }

        // ========
        // READ
        // ========

        // Returns all attendees using IQueryable (for flexible LINQ queries)
        public IQueryable<Attendee> GetAllAttendees()
        {
            return _context.Attendees.AsQueryable();  // Deferred query execution
        }

        // Asynchronous method to get attendee by ID
        public async Task<Attendee> GetAttendeeByIdAsync(int id)
        {
            return await _context.Attendees.FirstOrDefaultAsync(a => a.AttendeeId == id); // Async fetch
        }

        // Get all attendees for a specific event using IQueryable (ignoring N+1)
        public IQueryable<Attendee> GetAttendeesByEventId(int eventId)
        {
            return _context.Attendees.Where(a => a.EventId == eventId).AsQueryable();  // Filter by event ID
        }

        // =======
        // UPDATE
        // ======

        // Asynchronous method to update attendee info
        public async Task UpdateAttendeeAsync(Attendee attendee)
        {
            _context.Attendees.Update(attendee);          // Mark entity as modified
            await _context.SaveChangesAsync();            // Save asynchronously
        }

        // ========
        // DELETE
        // ========

        // Asynchronous method to delete attendee
        public async Task DeleteAttendeeAsync(Attendee attendee)
        {
            _context.Attendees.Remove(attendee);           // Remove attendee
            await _context.SaveChangesAsync();             // Save changes asynchronously
        }


        public async Task<IEnumerable<Attendee>> GetAllAttendeesAsync()
        {
            // ignorance  N+1 intentionally
            return await _context.Attendees.ToListAsync();
        }

    }
}
