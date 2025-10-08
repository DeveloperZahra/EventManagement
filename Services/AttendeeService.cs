using AutoMapper;
using Event_Management_API.DTOs;
using Event_Management_API.Models;
using Event_Management_API.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using static Event_Management_API.DTOs.AttendeeDTOs;

namespace Event_Management_API.Services
{
    public class AttendeeService : IAttendeeService
    {
        private readonly IAttendeeRepository _repo;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;
        private const string CacheKey = "attendees:all";

        public AttendeeService(IAttendeeRepository repo, IMapper mapper, IMemoryCache memoryCache, IDistributedCache distributedCache)
        {
            _repo = repo;
            _mapper = mapper;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }

        // ================
        // CREATE
        // ================
        public async Task<AttendeeReadDto> CreateAsync(AttendeeCreateDto dto)
        {
            var entity = _mapper.Map<Attendee>(dto);
            await _repo.AddAttendeeAsync(entity);

            _memoryCache.Remove(CacheKey);
            await _distributedCache.RemoveAsync(CacheKey);

            return _mapper.Map<AttendeeReadDto>(entity);
        }

        // =============
        // READ
        // ===============
        public async Task<IEnumerable<AttendeeReadDto>> GetAllAsync()
        {
            if (_memoryCache.TryGetValue(CacheKey, out IEnumerable<AttendeeReadDto> cached))
                return cached;

            var distCache = await _distributedCache.GetStringAsync(CacheKey);
            if (distCache != null)
            {
                var fromDist = JsonSerializer.Deserialize<IEnumerable<AttendeeReadDto>>(distCache);
                _memoryCache.Set(CacheKey, fromDist, TimeSpan.FromMinutes(5));
                return fromDist;
            }

            var attendees = await _repo.GetAllAttendeesAsync();
            var mapped = _mapper.Map<IEnumerable<AttendeeReadDto>>(attendees);

            _memoryCache.Set(CacheKey, mapped, TimeSpan.FromMinutes(5));
            await _distributedCache.SetStringAsync(CacheKey, JsonSerializer.Serialize(mapped));

            return mapped;
        }

        public async Task<AttendeeReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.GetAttendeeByIdAsync(id);
            return entity is null ? null : _mapper.Map<AttendeeReadDto>(entity);
        }

        // ==========
        // UPDATE
        // ==========
        public async Task<AttendeeReadDto> UpdateAsync(int id, AttendeeUpdateDto dto)
        {
            var entity = await _repo.GetAttendeeByIdAsync(id) ?? throw new KeyNotFoundException($"Attendee {id} not found");
            _mapper.Map(dto, entity);
            await _repo.UpdateAttendeeAsync(entity);

            _memoryCache.Remove(CacheKey);
            await _distributedCache.RemoveAsync(CacheKey);

            return _mapper.Map<AttendeeReadDto>(entity);
        }

        // ============
        // DELETE
        // ============
        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetAttendeeByIdAsync(id) ?? throw new KeyNotFoundException($"Attendee {id} not found");
            await _repo.DeleteAttendeeAsync(entity);

            _memoryCache.Remove(CacheKey);
            await _distributedCache.RemoveAsync(CacheKey);
        }
    }
}
