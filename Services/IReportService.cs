
namespace Event_Management_API.Services
{
    public interface IReportService
    {
        Task<object> GetUpcomingEventsReportAsync();
    }
}