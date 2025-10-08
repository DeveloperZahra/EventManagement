using Event_Management_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace Event_Management_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class ReportController : ControllerBase
    {
        private readonly EventManagementDB _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public ReportController(EventManagementDB context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // ==========================================================
        // GET: /api/report/upcoming
        // Description: Shows upcoming events within 30 days,
        // includes attendee count and calls an external API
        // ==========================================================
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingEvents()
        {
            var today = DateTime.UtcNow;
            var endDate = today.AddDays(30);

            // ✅ 1. Get upcoming events within 30 days
            var upcomingEvents = await _context.Events
                .Include(e => e.Attendees)
                .Where(e => e.Date >= today && e.Date <= endDate)
                .Select(e => new
                {
                    e.EventId,
                    e.Title,
                    e.Location,
                    e.Date,
                    e.MaxAttendees,
                    AttendeeCount = e.Attendees.Count, // ✅ 2. Include attendee count
                })
                .ToListAsync();

            // ✅ 3. Call external API (example: get weather or map info)
            var client = _httpClientFactory.CreateClient();
            var weatherData = await GetExternalWeatherAsync(client, "Muscat"); // sample call

            return Ok(new
            {
                ReportGeneratedAt = DateTime.UtcNow,
                TotalUpcomingEvents = upcomingEvents.Count,
                WeatherAPIResult = weatherData,
                Events = upcomingEvents
            });
        }

        // ==========================================================
        // Helper: Call an external weather API (for example)
        // ==========================================================
        private async Task<object?> GetExternalWeatherAsync(HttpClient client, string city)
        {
            try
            {
                // You can replace this URL with a real API like OpenWeatherMap
                var response = await client.GetAsync($"https://api.open-meteo.com/v1/forecast?latitude=23.6&longitude=58.5&daily=temperature_2m_max&timezone=auto");
                if (!response.IsSuccessStatusCode)
                    return new { Message = "Failed to fetch weather data" };

                var data = await response.Content.ReadFromJsonAsync<object>();
                return data;
            }
            catch (Exception ex)
            {
                return new { Error = ex.Message };
            }
        }
    }
}
