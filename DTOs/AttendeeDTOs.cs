namespace Event_Management_API.DTOs
{
    public class AttendeeDTOs
    {
        public class AttendeeCreateDto
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string? Phone { get; set; }
            public int EventId { get; set; }
        }

        public class AttendeeReadDto
        {
            public int AttendeeId { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public DateTime RegisteredAt { get; set; }
            public int EventId { get; set; }
        }

        public class AttendeeUpdateDto
        {
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
        }
    }
}
