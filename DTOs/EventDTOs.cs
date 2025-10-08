namespace Event_Management_API.DTOs
{
    public class EventDTOs
    {
        public class EventCreateDto
        {
            public string Title { get; set; }
            public string? Description { get; set; }
            public DateTime Date { get; set; }
            public string Location { get; set; }
            public int MaxAttendees { get; set; }
        }

        public class EventReadDto
        {
            public int EventId { get; set; }
            public string Title { get; set; }
            public string? Description { get; set; }
            public DateTime Date { get; set; }
            public string Location { get; set; }
            public int MaxAttendees { get; set; }
            public int AttendeeCount { get; set; }
        }

        public class EventUpdateDto
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public DateTime? Date { get; set; }
            public string? Location { get; set; }
            public int? MaxAttendees { get; set; }
        }
    }
}
