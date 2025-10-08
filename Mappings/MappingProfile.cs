using AutoMapper;
using Event_Management_API.DTOs;
using Event_Management_API.Models;
using static Event_Management_API.DTOs.AttendeeDTOs;
using static Event_Management_API.DTOs.EventDTOs;

namespace Event_Management_API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Event mappings
            CreateMap<Event, EventReadDto>()
                .ForMember(dest => dest.AttendeeCount,
                           opt => opt.MapFrom(src => src.Attendees.Count));
            CreateMap<EventCreateDto, Event>();
            CreateMap<EventUpdateDto, Event>();

            // Attendee mappings
            CreateMap<Attendee, AttendeeReadDto>();
            CreateMap<AttendeeCreateDto, Attendee>();
            CreateMap<AttendeeUpdateDto, Attendee>();
        }
    }
}
