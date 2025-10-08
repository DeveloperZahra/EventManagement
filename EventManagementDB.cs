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


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Replace with your actual connection string
                optionsBuilder.UseSqlServer("Server=.;Database=EventManagementDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    Title = "Dev Summit",
                    Date = new DateTime(2025, 10, 20),  
                    Location = "Muscat",
                    MaxAttendees = 200
                },
                new Event
                {
                    EventId = 2,
                    Title = "AI Meetup",
                    Date = new DateTime(2025, 11, 10), 
                    Location = "Dubai",
                    MaxAttendees = 150
                }
            );


            modelBuilder.Entity<Attendee>(a =>
            {
                a.Property(p => p.FullName).IsRequired().HasMaxLength(80);
                a.Property(p => p.Email).IsRequired();
                a.HasIndex(p => p.Email).IsUnique();
            });
        }
    }
}
