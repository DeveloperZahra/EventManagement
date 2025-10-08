using AutoMapper;
using Event_Management_API.Models;
using Event_Management_API.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using static Event_Management_API.DTOs.EventDTOs;

namespace Event_Management_API.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repo;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;
        private const string CacheKey = "events:all";

        public EventService(IEventRepository repo, IMapper mapper, IMemoryCache cache, IDistributedCache distributedCache)
        {
            _repo = repo;
            _mapper = mapper;
            _memoryCache = cache;
            _distributedCache = distributedCache;
        }
        // ==========
        // CREATE
        // =========

        public async Task<EventReadDto> CreateAsync(EventCreateDto dto)
        {
            var entity = _mapper.Map<Event>(dto);
            await _repo.AddEventAsync(entity);
            await _repo.SaveChangesAsync();

            // Invalidate cache
            _memoryCache.Remove(CacheKey);
            await _distributedCache.RemoveAsync(CacheKey);

            return _mapper.Map<EventReadDto>(entity);
        }

        // =======
        // READ
        // ======

        public async Task<IEnumerable<EventReadDto>> GetAllAsync()
        {
            // Check In-Memory cache first
            if (_memoryCache.TryGetValue(CacheKey, out IEnumerable<EventReadDto> cached))
                return cached;

            // Check Distributed cache second
            var distCache = await _distributedCache.GetStringAsync(CacheKey);
            if (distCache != null)
            {
                var fromDist = JsonSerializer.Deserialize<IEnumerable<EventReadDto>>(distCache);
                _memoryCache.Set(CacheKey, fromDist, TimeSpan.FromMinutes(5));
                return fromDist;
            }

            var events = await _repo.GetAllEventsAsync();
            var mapped = _mapper.Map<IEnumerable<EventReadDto>>(events);

            // Store in both caches
            _memoryCache.Set(CacheKey, mapped, TimeSpan.FromMinutes(5));
            await _distributedCache.SetStringAsync(CacheKey, JsonSerializer.Serialize(mapped));

            return mapped;
        }


        public async Task<EventReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetEventByIdAsync(id);
            return entity is null ? null : _mapper.Map<EventReadDto>(entity);
        }


        // ========
        // UPDATE
        // ========
        public async Task<EventReadDto> UpdateAsync(int id, EventUpdateDto dto)
        {
            var entity = await _repo.GetEventByIdAsync(id) ?? throw new KeyNotFoundException($"Event {id} not found");
            _mapper.Map(dto, entity);
            await _repo.UpdateEventAsync(entity);

            _memoryCache.Remove(CacheKey);
            await _distributedCache.RemoveAsync(CacheKey);

            return _mapper.Map<EventReadDto>(entity);
        }

        // ========
        // DELETE
        // ========

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetEventByIdAsync(id) ?? throw new KeyNotFoundException($"Event {id} not found");
            await _repo.DeleteEventAsync(entity);

            _memoryCache.Remove(CacheKey);
            await _distributedCache.RemoveAsync(CacheKey);
        }

    }
}
