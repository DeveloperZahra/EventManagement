using AutoMapper;
using Event_Management_API.Models;
using Event_Management_API.DTOs;

namespace Event_Management_API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Event Mapping
            CreateMap<Event, EventDTOs.EventReadDto>().ReverseMap();
            CreateMap<EventDTOs.EventCreateDto, Event>();
            CreateMap<EventDTOs.EventUpdateDto, Event>();

            // Attendee Mapping
            CreateMap<Attendee, AttendeeDTOs.AttendeeReadDto>().ReverseMap();
            CreateMap<AttendeeDTOs.AttendeeCreateDto, Attendee>();
            CreateMap<AttendeeDTOs.AttendeeUpdateDto, Attendee>();
        }
    }
}
