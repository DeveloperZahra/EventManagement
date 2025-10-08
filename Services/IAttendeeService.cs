using Event_Management_API.DTOs;

namespace Event_Management_API.Services
{
    public interface IAttendeeService
    {
        Task<AttendeeDTOs.AttendeeReadDto> CreateAsync(AttendeeDTOs.AttendeeCreateDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<AttendeeDTOs.AttendeeReadDto>> GetAllAsync();
        Task<AttendeeDTOs.AttendeeReadDto?> GetByIdAsync(int id);
        Task<AttendeeDTOs.AttendeeReadDto> UpdateAsync(int id, AttendeeDTOs.AttendeeUpdateDto dto);
    }
}