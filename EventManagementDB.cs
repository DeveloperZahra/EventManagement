using Event_Management_API.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Event_Management_API
{
    public class EventManagementDB : DbContext
    {

        public EventManagementDB(DbContextOptions<EventManagementDB> opt) : base(opt) { }
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Attendee> Attendees => Set<Attendee>();
    }
}
