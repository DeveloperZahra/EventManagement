using Event_Management_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace Event_Management_API.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly EventManagementDB _context;          // Database context
        private readonly IMemoryCache _memoryCache;        // In-memory cache for quick access
        private readonly IDistributedCache _distributedCache; // Distributed cache


        private const string CacheKey = "Events"; // Common cache key for events

        // Constructor to inject dependencies
        public EventRepository(EventManagementDB context, IMemoryCache memoryCache, IDistributedCache distributedCache)
        {
            _context = context;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }


        // =======
        // CREATE
        // =======

        //Adding a new Event 
        public async Task AddEventAsync(Event evt)
        {
            await _context.Events.AddAsync(evt);
            await _context.SaveChangesAsync();
            _memoryCache.Remove(CacheKey); // Invalidate cache after write
        }


        // ========
        // READ
        // ========

        // Get all events (returns IQueryable)
        public IQueryable<Event> GetAllEvents()
        {
            // Returns IQueryable for further filtering/sorting outside the repo
            return _context.Events.AsQueryable();
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            // intentionally ignoring N+1
            return await _context.Events.ToListAsync();
        }

        // Get event by ID (Asynchronous)
        public async Task<Event?> GetEventByIdAsync(int id)
        {
            return await _context.Events.FirstOrDefaultAsync(e => e.EventId == id);
        }


        // =======
        // UPDATE
        // ======

        // Update existing event (Asynchronous)
        public async Task UpdateEventAsync(Event evt)
        {
            _context.Events.Update(evt);
            await _context.SaveChangesAsync();
            _memoryCache.Remove(CacheKey);
        }


        // ========
        // DELETE
        // ========

        // Delete an event (Asynchronous)
        public async Task DeleteEventAsync(Event evt)
        {
            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();
            _memoryCache.Remove(CacheKey);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
