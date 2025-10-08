using Event_Management_API.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Event_Management_API
{
    public class EventManagementDB : DbContext
    {

        public EventManagementDB(DbContextOptions<EventManagementDB> opt) : base(opt) { }

        //================
        //DbSet Decleration
        //=================
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Attendee> Attendees => Set<Attendee>();


        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Event>(e =>
            {
                e.Property(p => p.Title).IsRequired().HasMaxLength(100);
                e.Property(p => p.Description).HasMaxLength(300);
                e.Property(p => p.Location).IsRequired().HasMaxLength(100);
                e.Property(p => p.MaxAttendees).IsRequired();
                e.HasMany(p => p.Attendees).WithOne(a => a.Event).HasForeignKey(a => a.EventId);
                e.HasData(
                    new Event { EventId = 1, Title = "Dev Summit", Date = DateTime.UtcNow.AddDays(10), Location = "Muscat", MaxAttendees = 200 },
                    new Event { EventId = 2, Title = "AI Meetup", Date = DateTime.UtcNow.AddDays(25), Location = "Dubai", MaxAttendees = 120 }
                );
            });



            mb.Entity<Attendee>(a =>
            {
                a.Property(p => p.FullName).IsRequired().HasMaxLength(80);
                a.Property(p => p.Email).IsRequired();
                a.HasIndex(p => p.Email).IsUnique();
            });
        }
    }
}
