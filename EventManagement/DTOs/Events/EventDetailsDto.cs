namespace EventManagement.DTOs.Events
{
    public class EventDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string EventTypeName { get; set; } = null!;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string Location { get; set; } = null!;
        public int Capacity { get; set; }
        public string? ImageUrl { get; set; }
        public int ConfirmedCount { get; set; }
        public int WaitlistedCount { get; set; }
        public bool IsFull { get; set; }
        public List<string> Tags { get; set; } = new();
        public string CreatedBy { get; set; } = null!;
    }

}
