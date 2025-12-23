using EventManagement.Models;

namespace EventManagement.QueryObjects
{
    public class EventQueryObject
    {
        public List<int>? EventTypeId { get; init; } = null;
        public DateOnly? From { get; init; } = null;
        public DateOnly? To { get; init; } = null;
        public List<string>? Capacity { get; init; } = null;
        public string? MyStatus { get; init; } = null;
        public int Page { get; init; } = 1; 
        public int PageSize { get; init; } = 20;
    }
}
