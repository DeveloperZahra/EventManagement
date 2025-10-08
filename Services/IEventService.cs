using Event_Management_API.DTOs;

namespace Event_Management_API.Services
{
    public interface IEventService
    {
        Task<EventDTOs.EventReadDto> CreateAsync(EventDTOs.EventCreateDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<EventDTOs.EventReadDto>> GetAllAsync();
        Task<EventDTOs.EventReadDto?> GetByIdAsync(int id);
        Task<EventDTOs.EventReadDto> UpdateAsync(int id, EventDTOs.EventUpdateDto dto);
    }
}